"""Legacy Flask HTTP bridge for controlling Robosapien v1 from a Raspberry Pi."""

from __future__ import annotations

import atexit
import os
import threading
from collections.abc import Callable

import robo
from flask import Flask, jsonify, request


def create_app(
    *,
    gpio_pin: int | None = None,
    robo_factory: Callable[[int], robo.Robo] | None = None,
) -> Flask:
    """Create the Flask application with a shared, lifecycle-managed Robo driver."""
    app = Flask(__name__)
    pin = gpio_pin if gpio_pin is not None else int(os.environ.get("ROBO_GPIO_PIN", "21"))
    factory = robo_factory if robo_factory is not None else robo.Robo
    command_codes = robo.load_command_codes()
    formatted_codes = {name: f"0x{code:02X}" for name, code in command_codes.items()}

    state: dict[str, robo.Robo | None] = {"driver": None}
    state_lock = threading.Lock()

    def get_driver() -> robo.Robo:
        with state_lock:
            if state["driver"] is None:
                state["driver"] = factory(pin)
            return state["driver"]

    def shutdown_driver() -> None:
        with state_lock:
            driver = state["driver"]
            if driver is not None:
                driver.clean_up()
                state["driver"] = None

    atexit.register(shutdown_driver)
    app.extensions["robo_shutdown"] = shutdown_driver

    @app.route("/", methods=["GET"])
    def index():
        return jsonify({"status": "ok", "bridge": "pi-legacy", "gpio_pin": pin})

    @app.route("/commands", methods=["GET"])
    def get_commands():
        return jsonify(formatted_codes), 200

    @app.route("/send", methods=["GET", "POST"])
    def send_command():
        if request.method == "GET":
            return jsonify(formatted_codes), 200

        payload = request.get_json(silent=True) or {}
        raw_command = payload.get("code") or payload.get("code_to_send") or request.form.get("code_to_send")
        if raw_command is None:
            return jsonify({"error": "Missing 'code' or 'code_to_send'"}), 400

        try:
            resolved = robo.resolve_code(raw_command, command_codes)
        except (KeyError, TypeError, ValueError) as exc:
            return jsonify({"error": str(exc)}), 400

        try:
            driver = get_driver()
            driver.send_code(resolved)
        except RuntimeError as exc:
            return jsonify({"error": str(exc)}), 503

        return jsonify(
            {
                "status": "sent",
                "command": raw_command,
                "code": f"0x{resolved:02X}",
            }
        ), 200

    return app


app = create_app()


if __name__ == "__main__":
    host = os.environ.get("ROBO_HOST", "127.0.0.1")
    port = int(os.environ.get("ROBO_PORT", "5000"))
    debug = os.environ.get("ROBO_DEBUG", "false").lower() in {"1", "true", "yes"}
    app.run(host=host, port=port, debug=debug)
