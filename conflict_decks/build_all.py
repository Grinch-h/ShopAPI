# -*- coding: utf-8 -*-
"""Сборка всех колод."""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

from deck_lib import build_deck
from content_decks import TOPICS

OUT = os.path.join(HERE, "out")

if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    for name, topic in TOPICS:
        path = os.path.join(OUT, name)
        build_deck(topic, path)
        print("saved:", path)
