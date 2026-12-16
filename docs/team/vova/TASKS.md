# Vova task board

| ID | Task | Priority | Status | Dependencies | Ready criteria |
|---|---|---|---|---|---|
| VOV-01 | Review Game, pipeline, asset and UI-facing contracts | P0 | DONE (joint sign-off relayed by Daniil) | Parallel with DAN-01; joint sign-off | Agreed capability versioning, diagnostics and pipeline result shape are reflected in shared contracts |
| VOV-02 | Split shell into dedicated section views/view models | P0 | DONE | UI architecture review | Eight section views integrated and reviewed; demo status remains explicit |
| VOV-03 | Review selected Minecraft edition/version/loader target | P0 | DONE | Product agreement | Java 1.20.1 / Forge 47.4.28 baseline accepted; adapter remains Planned pending runtime integration |
| VOV-04 | Define reproducible mod project fixture and build lifecycle | P1 | DONE | VOV-03, contract review | Fixture builds on Java 17 and verifies package contents/hash; client test is future work |
| VOV-05 | Design game registry and adapter capability reporting | P1 | DONE | VOV-01, VOV-03 | Versioned capability reporting and unsupported cases pass checks; built-in adapter remains Planned |
| VOV-06 | Define asset manifest/provenance model | P2 | DONE | VOV-01 | Manifest validates provenance fields and transformations; import, storage and full licensing policy remain future work |

VOV-01 through VOV-06 were reviewed as an integrated foundation on 2026-12-16 per Daniil's report that both owners checked the result and found it acceptable. This records review status, not authorship of the supplied files. The local `MODNEX-Vova` source folder is kept outside the Git changeset. It does not claim live client testing, installation support, persistent asset processing, or a production adapter.
