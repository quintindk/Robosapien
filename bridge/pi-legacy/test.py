"""Interactive bench smoke test for the legacy Raspberry Pi pigpio bridge."""

from __future__ import annotations

import os

import robo


def main() -> None:
    pin = int(os.environ.get("ROBO_GPIO_PIN", "21"))
    codes = robo.load_command_codes()

    with robo.Robo(pin) as rs:
        rs.send_code(codes["CONTROL_WakeUp"])
        input("Press Enter for arm sequence...")

        for cmd in (
            "MOVE_RightArmOut",
            "MOVE_RightArmIn",
            "MOVE_RightArmOut",
            "MOVE_RightArmUp",
            "MOVE_RightArmDown",
            "MOVE_RightArmUp",
            "MOVE_RightArmDown",
            "MOVE_LeftArmOut",
            "MOVE_LeftArmIn",
            "MOVE_LeftArmOut",
            "MOVE_LeftArmUp",
            "MOVE_LeftArmDown",
            "MOVE_LeftArmUp",
            "MOVE_LeftArmDown",
        ):
            rs.send_code(codes[cmd])

        input("Press Enter for tilt and lean sequence...")
        for _ in range(2):
            for cmd in (
                "MOVE_TiltBodyLeft",
                "MOVE_TiltBodyRight",
                "MOVE_LeanBackward",
                "MOVE_LeanForward",
            ):
                rs.send_code(codes[cmd])

        rs.send_code(codes["MOVE_LeftArmDown"])
        rs.send_code(codes["MOVE_RightArmDown"])

        input("Press Enter for High 5...")
        rs.send_code(codes["MOVE_High5"])

        input("Press Enter for Roar...")
        rs.send_code(codes["PLAY_Roar"])

        input("Press Enter to sleep...")
        rs.send_code(codes["CONTROL_Sleep"])

    print("Finished")


if __name__ == "__main__":
    main()
