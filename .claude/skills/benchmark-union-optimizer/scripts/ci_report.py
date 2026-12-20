"""Builds report data from the BenchmarkDotNet *-report-full-compressed.json files of a CI run.

Usage: python .claude/skills/benchmark-union-optimizer/scripts/ci_report.py <artifacts-dir> [report|classify]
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
                d = ex["mean"] - r["mean"]
                if d <= 0 and ex["alloc"] <= r["alloc"]:
                    continue  # Extreme wins or ties
                noise = max(ex["ci"], r["ci"], ex["std"], r["std"])
                rel = d / r["mean"] if r["mean"] else 0
                extra_alloc = ex["alloc"] > r["alloc"]
                if abs(d) < noise or (abs(rel) < 0.03 and not extra_alloc):
                    cls = "IRRELEVANT"
                elif ex["ci"] / ex["mean"] > 0.05 or r["ci"] / r["mean"] > 0.05 or abs(d) < 2 * noise:
                    cls = "NEEDS RERUN"
                else:
                    cls = "CONFIRMED"
                out.append((rel, name, key, r["variant"], ex["mean"], r["mean"], ex["alloc"], r["alloc"], cls))
    for rel, name, key, v, em, om, ea, oa, cls in sorted(out, reverse=True):
        print(f"{cls}\t{name}\t{key}\t{v}\tExtreme={em:.4f}\tOther={om:.4f}\tdelta={rel*100:+.1f}%\talloc {ea} vs {oa}")


if __name__ == "__main__":
    env, classes = load(sys.argv[1])
    (classify if len(sys.argv) > 2 and sys.argv[2] == "classify" else report)(env, classes)
