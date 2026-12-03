# Fitness.Api

API pro fitness centrum FitZone. Obsahuje seznam tri lekci a detail lekce podle ID.

Otevri `Fitness.Api.csproj` ve Visual Studiu s .NET 10 a spust profil **https**. Otevre se Scalar na https://localhost:7203/scalar.

Pozadavky jsou v souboru `Fitness.Api.http`. Seznam a existujici ID vraci 200, neexistujici ID vraci 404.

Data jsou ulozena v InMemoryLessonRepository. LessonService kontroluje ID a LessonsController vraci HTTP odpovedi. Repository je registrovano jako Singleton a Service jako Scoped.
