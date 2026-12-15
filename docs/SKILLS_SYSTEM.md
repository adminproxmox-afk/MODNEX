# Skills system

The Skills page is a planned catalog; the current project contains no executable skill definitions. Categories in scope include Game Modding, Game Engine Knowledge, 3D Modeling, Texturing, Animation, Sound Design, and Build & Testing.

A skill should be versioned metadata plus scoped instructions, declared tools/capabilities, compatible game/adapter versions, provenance/license, content hash and typed trust state. `ISkillsCatalog.ResolveAsync` resolves against the full `GameTarget`; `ResolvedSkillReference` pins key/version/source/hash/trust inside the brief context. Resolution should be deterministic and visible in the task brief. Skills do not grant permissions; execution policy remains separate. Validate manifests, constrain file references to package roots, and require review for third-party sources. Avoid downloading or executing skills silently.
