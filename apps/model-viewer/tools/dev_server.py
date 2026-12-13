"""Static dev server for the model viewer with a screenshot endpoint.

    python tools/dev_server.py [port]

GET serves the app directory; POST /__shot accepts `{"data": "data:image/jpeg;base64,..."}`
and writes it to `.shots/shot-N.jpg`, which is handy for automated visual checks
when the browser's own screenshot API is unavailable.
"""

from __future__ import annotations

import base64
import json
import sys
import time
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path

APP_DIR = Path(__file__).resolve().parents[1]
SHOTS = APP_DIR / ".shots"


class Handler(SimpleHTTPRequestHandler):
    def __init__(self, *args, **kwargs):
        super().__init__(*args, directory=str(APP_DIR), **kwargs)

    def log_message(self, fmt, *args):  # quieter console
        pass

    def end_headers(self):
        if self.path.split("?")[0].endswith((".js", ".css", ".json", ".html", ".glb")):
            self.send_header("Cache-Control", "no-store, max-age=0")
        super().end_headers()

    def do_POST(self):
        if self.path != "/__shot":
            self.send_error(404)
            return
        length = int(self.headers.get("Content-Length", 0))
        body = self.rfile.read(length)
        payload = json.loads(body)
        data = payload["data"].split(",", 1)[-1]
        SHOTS.mkdir(exist_ok=True)
        name = Path(payload.get("name") or f"shot-{int(time.time() * 1000)}").name
        path = SHOTS / f"{name}.jpg"
        path.write_bytes(base64.b64decode(data))
        self.send_response(200)
        self.send_header("Content-Type", "application/json")
        self.end_headers()
        self.wfile.write(json.dumps({"path": str(path)}).encode())


def main():
    port = int(sys.argv[1]) if len(sys.argv) > 1 else 8765
    server = ThreadingHTTPServer(("127.0.0.1", port), Handler)
    print(f"serving {APP_DIR} on http://127.0.0.1:{port}")
    server.serve_forever()


if __name__ == "__main__":
    main()
