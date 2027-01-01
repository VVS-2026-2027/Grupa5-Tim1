import json
from datetime import datetime
from importlib import import_module

try:
    plt = import_module("matplotlib.pyplot")
except ModuleNotFoundError:
    raise ModuleNotFoundError(
        "Matplotlib is required. Install it with 'python -m pip install matplotlib'."
    )

vus_t, vus_y = [], []
dur_t, dur_y = [], []
t0 = None

with open("load-test/results.json", "r", encoding="utf-8") as f:
    for line in f:
        row = json.loads(line)
        if row.get("type") != "Point":
            continue
        metric = row.get("metric")
        data = row.get("data", {})
        ts = datetime.fromisoformat(data["time"].replace("Z", "+00:00")).timestamp()
        if t0 is None:
            t0 = ts
        sec = ts - t0
        val = data.get("value")
        if metric == "vus":
            vus_t.append(sec)
            vus_y.append(val)
        elif metric == "http_req_duration":
            dur_t.append(sec)
            dur_y.append(val)

# 1. Stvarna krivulja VUs kroz vrijeme
plt.figure(figsize=(9, 4))
plt.plot(vus_t, vus_y, linewidth=2)
plt.title("Stvarni broj aktivnih korisnika (VUs) kroz vrijeme")
plt.xlabel("Vrijeme (s)")
plt.ylabel("VUs")
plt.grid(True, linestyle="--", alpha=0.5)
plt.tight_layout()
plt.savefig("dodatak_izvjestaju/vus-kroz-vrijeme.png", dpi=180)
plt.close()

# 2. Stvarna krivulja vremena odziva kroz vrijeme
plt.figure(figsize=(9, 4))
plt.scatter(dur_t, dur_y, s=10, alpha=0.6)
plt.title("Vrijeme odziva (http_req_duration) kroz vrijeme")
plt.xlabel("Vrijeme (s)")
plt.ylabel("ms")
plt.grid(True, linestyle="--", alpha=0.5)
plt.tight_layout()
plt.savefig("dodatak_izvjestaju/vrijeme-odziva.png", dpi=180)
plt.close()