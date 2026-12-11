#!/usr/bin/env bash
# Fetches a small, fast, Arabic-capable instruct model in 4-bit GGUF.
# Qwen2.5-1.5B-Instruct Q4_K_M: ~1.0 GB, runs on CPU, good enough for intent + short answers.
set -euo pipefail
MODEL_DIR=${MODEL_DIR:-./models}
MODEL_FILE=qwen2.5-1.5b-instruct-q4_k_m.gguf
URL="https://huggingface.co/Qwen/Qwen2.5-1.5B-Instruct-GGUF/resolve/main/qwen2.5-1.5b-instruct-q4_k_m.gguf"

mkdir -p "$MODEL_DIR"
if [ -f "$MODEL_DIR/$MODEL_FILE" ]; then
  echo "already present: $MODEL_DIR/$MODEL_FILE"
  exit 0
fi

echo "downloading $MODEL_FILE (~1.0 GB)"
curl -L --fail --progress-bar "$URL" -o "$MODEL_DIR/$MODEL_FILE"
echo "done: $MODEL_DIR/$MODEL_FILE"
