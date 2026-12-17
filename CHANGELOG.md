# Changelog

## [Unreleased]
### Changed
- Random selectors take an optional `System.Func<float>` returning a value in [0, 1] for seeded, reproducible picks; without one they use `UnityEngine.Random`.
- Minimum Unity is 6000.0.
- Removed unused assembly references and `using System;`.
