# 06 — Voice Pipeline

## Client (browser/PWA)
- AudioWorklet captures 16 kHz mono PCM16, 20 ms frames, echo cancellation/noise suppression on.
- Client VAD (Silero VAD via ONNX Runtime Web) for endpointing + barge-in detection.
- Wake word (optional, Phase 3b): openWakeWord/Porcupine-class **on client**, so no always-on streaming to server. Push-to-talk always available.
- Audio playback via queued `AudioBufferSourceNode`; instant stop on barge-in.

## Server flow
`AudioChunk → STT stream → partial/final transcripts → Orchestrator → text stream → SentenceSplitter → TTS → AudioChunk`
- Sentence splitter handles Arabic punctuation (، ؟ .) and numbers/decimals.
- Pre-TTS **text normalizer**: expand numbers to words (Arabic number-to-words with Egyptian phrasing options), currency, percent, dates, abbreviations; strip markdown.
- **Barge-in**: client sends `interrupt`; server cancels LLM + TTS tokens, flushes audio queue, keeps partial answer in history marked `interrupted`.
- **Filler/acks**: for slow tools, speak a short acknowledgment ("ثانية واحدة أجيبلك الأرقام").
- Endpointing: 500–700 ms silence default, tunable per tenant.

## Quality targets
Egyptian Arabic WER on domain eval ≤ 15% (stretch ≤ 10%); entity (branch/product) recall ≥ 95% with vocabulary biasing + fuzzy resolver; TTS MOS subjective ≥ 4/5 by 5 native listeners.

## Bake-off protocol (Phase 0)
Collect/record 200 utterances (5 speakers, mixed noise) of real manager questions. Run candidate STT (size × quantization), measure WER, entity accuracy, RTF, RAM. Same for TTS: latency to first chunk, naturalness panel, number pronunciation errors. Record results in `docs/benchmarks/` and decide via ADR.

## Resilience
STT/TTS sidecars health-checked; circuit breakers (Polly); fallback to text-only; queue limits; per-session audio max 60 s.
