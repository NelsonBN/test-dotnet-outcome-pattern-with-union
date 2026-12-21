"""Builds report data from the BenchmarkDotNet *-report-full-compressed.json files of a CI run.

Usage: python .claude/skills/benchmark-union-optimizer/scripts/ci_report.py <artifacts-dir> [report|classify|status]
       python .../ci_report.py <before-dir> compare <after-dir>
"""
import glob
import json
import os
import sys

EXTREME = "UnionCustomExtreme"
BASE = "UnionCustom"


def variant(method):
    return method.split("_")[0]


def load(root):
    classes = {}
    env = None
    for f in sorted(glob.glob(os.path.join(root, "**", "*-report-full-compressed.json"), recursive=True)):
        d = json.load(open(f))
        env = env or d["HostEnvironmentInfo"]
        name = d["Title"].split(".")[-1].split("-")[0]
        rows = {}
        for b in d["Benchmarks"]:
            s = b["Statistics"]
            if s is None:
                continue
            key = b["Parameters"] or ""
            rows.setdefault(key, []).append({
                "method": b["Method"],
                "variant": variant(b["Method"]),
                "mean": s["Mean"],
                "error": s["StandardError"] * 2.0,  # approx half width of the 99.9 % CI shown by BDN
                "ci": (s["ConfidenceInterval"]["Margin"]),
                "std": s["StandardDeviation"],
                "gen0": b["Memory"]["Gen0Collections"] / max(b["Memory"]["TotalOperations"], 1) * 1000,
                "alloc": b["Memory"]["BytesAllocatedPerOperation"],
                "cpu": d["HostEnvironmentInfo"]["ProcessorName"],
            })
        classes[name] = rows
    return env, classes


def fmt(v):
    return f"{v:.4f}" if v < 1 else f"{v:.2f}"


def report(env, classes):
    print(f"Runner: {env['ProcessorName']}, {env['OsVersion']}, {env['RuntimeVersion']}, SDK {env['DotNetCliVersion']}, BDN {env['BenchmarkDotNetVersion']}\n")
    for name, groups in classes.items():
        for key, rows in groups.items():
            base = next((r for r in rows if r["variant"] == BASE), None)
            print(f"### {name}" + (f" ({key})" if key else ""))
            print("\n| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |\n|---|---:|---:|---:|---:|---:|---:|")
            for r in sorted(rows, key=lambda r: r["mean"]):
                ratio = r["mean"] / base["mean"] if base and base["mean"] else float("nan")
                tag = " (baseline)" if r is base else ""
                print(f"| {r['method']}{tag} | {fmt(r['mean'])} | {fmt(r['ci'])} | {fmt(r['std'])} | {ratio:.2f} | {r['gen0']:.4f} | {r['alloc']} |")
            print()


def judge(ex, r):
    """Returns (class, relative delta) of Extreme against another variant, or None when Extreme wins or ties."""
    d = ex["mean"] - r["mean"]
    extra_alloc = ex["alloc"] > r["alloc"]
    if d <= 0 and not extra_alloc:
        return None
    noise = max(ex["ci"], r["ci"], ex["std"], r["std"])
    rel = d / r["mean"] if r["mean"] else 0.0
    if abs(d) < noise or (abs(rel) < 0.03 and not extra_alloc):
        return "IRRELEVANT", rel
    # Under 1 ns the loop overhead and code alignment dominate: one run cannot confirm it.
    if max(ex["mean"], r["mean"]) < 1.0 or ex["ci"] / ex["mean"] > 0.05 or r["ci"] / r["mean"] > 0.05 or abs(d) < 2 * noise:
        return "NEEDS RERUN", rel
    return "CONFIRMED", rel


def classify(env, classes):
    out = []
    for name, groups in classes.items():
        for key, rows in groups.items():
            ex = next((r for r in rows if r["variant"] == EXTREME), None)
            if not ex:
                continue
            for r in rows:
                if r is ex:
                    continue
                j = judge(ex, r)
                if j:
                    out.append((j[1], name, key, r["variant"], ex["mean"], r["mean"], ex["alloc"], r["alloc"], j[0]))
    for rel, name, key, v, em, om, ea, oa, cls in sorted(out, reverse=True):
        print(f"{cls}	{name}	{key}	{v}	Extreme={em:.4f}	Other={om:.4f}	delta={rel*100:+.1f}%	alloc {ea} vs {oa}")


def status(env, classes):
    """Matrix scenario x variant: WINS (Extreme faster, equal or IRRELEVANT) or CONTINUE (lost), plus 'Loses to'."""
    variants = ["RecordStruct", "Struct", "ReadonlyStruct", "Class", "RecordClass", "Union", BASE]
    print("| Scenario | Extreme (ns / B) | " + " | ".join(variants) + " | Loses to |")
    print("|---|---|" + "---|" * len(variants) + "---|")
    wins = cont = 0
    worst = []
    for name, groups in classes.items():
        for key, rows in groups.items():
            ex = next((r for r in rows if r["variant"] == EXTREME), None)
            if not ex:
                continue
            cells, loses = [], []
            for v in variants:
                r = next((x for x in rows if x["variant"] == v), None)
                if not r:
                    cells.append("n/a")
                    continue
                j = judge(ex, r)
                dm = (ex["mean"] - r["mean"]) / r["mean"] * 100 if r["mean"] else 0
                da = ex["alloc"] - r["alloc"]
                if not j or j[0] == "IRRELEVANT":
                    wins += 1
                    cells.append(f"WINS ({dm:+.0f}%, {da:+d} B)")
                else:
                    cont += 1
                    cells.append(f"CONTINUE {j[0]} ({dm:+.0f}%, {da:+d} B)")
                    loses.append((dm, f"{v} {dm:+.0f}%"))
                    worst.append((dm, f"{name[:-10]} {key}".strip(), v, j[0]))
            lt = ", ".join(t for _, t in sorted(loses, reverse=True)) or "none"
            label = (name[:-10] + (f" ({key})" if key else ""))
            print(f"| {label} | {fmt(ex['mean'])} / {ex['alloc']} | " + " | ".join(cells) + f" | {lt} |")
    print()
    print(f"WINS: {wins}, CONTINUE: {cont}, LIMIT: 0")
    print()
    print("Rows still CONTINUE, worst first:")
    print()
    for dm, label, v, c in sorted(worst, reverse=True)[:25]:
        print(f"- {label} vs {v}: {dm:+.0f}% ({c})")


def compare(before_dir, after_dir):
    """Compares two CI runs. GitHub assigns a different CPU to each job, so a class is compared across runs only when both
    ran on the same CPU model. The ratio of Extreme to Struct inside one class is always valid (same machine, same run)."""
    _, before = load(before_dir)
    _, after = load(after_dir)
    print("Same-CPU pairs (Extreme Mean in ns):")
    print()
    print("| Scenario | CPU | Before | After | Change |")
    print("|---|---|---:|---:|---:|")
    for name in sorted(before):
        if name not in after:
            continue
        for key in before[name]:
            if key not in after[name]:
                continue
            b = next((r for r in before[name][key] if r["variant"] == EXTREME), None)
            a = next((r for r in after[name][key] if r["variant"] == EXTREME), None)
            if b and a and b["cpu"] == a["cpu"]:
                label = name[:-10] + (f" ({key})" if key else "")
                print(f"| {label} | {b['cpu']} | {fmt(b['mean'])} | {fmt(a['mean'])} | {(a['mean'] / b['mean'] - 1) * 100:+.1f} % |")
    print()
    print("Extreme / Struct inside each class (same machine in the same run):")
    print()
    print("| Scenario | Before | After |")
    print("|---|---:|---:|")
    for name in sorted(before):
        if name not in after:
            continue
        for key in before[name]:
            if key not in after[name]:
                continue
            cells = []
            for run in (before, after):
                e = next((r for r in run[name][key] if r["variant"] == EXTREME), None)
                t = next((r for r in run[name][key] if r["variant"] == "Struct"), None)
                cells.append(f"{e['mean'] / t['mean']:.2f}x" if e and t and t["mean"] >= 0.3 else "n/a")
            label = name[:-10] + (f" ({key})" if key else "")
            print(f"| {label} | {cells[0]} | {cells[1]} |")


if __name__ == "__main__":
    env, classes = load(sys.argv[1])
    mode = sys.argv[2] if len(sys.argv) > 2 else "report"
    if mode == "compare":
        compare(sys.argv[1], sys.argv[3])
    else:
        {"report": report, "classify": classify, "status": status}[mode](env, classes)
