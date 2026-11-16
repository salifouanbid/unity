using System;
using UnityEngine;

[Serializable] public class AstraProfilesFile { public int schemaVersion; public AstraProfile[] profiles; }
[Serializable] public class AstraProfile {
    public string id; public string nameKey; public ScientificData scientific; public GameplayData gameplay; public string[] nasaSources;
}
[Serializable] public class ScientificData {
    public float gravityEarthScale; public float gravityMps2; public string atmosphere; public float rotationPeriodHours; public float surfacePressureEarthScale; public float surfaceTemperatureC; public string[] terrain;
}
[Serializable] public class GameplayData {
    public string mobilityModel; public string traction; public string atmosphericDrag; public string[] hazards;
}
[Serializable] public class ScenarioFile { public int schemaVersion; public Scenario[] scenarios; }
[Serializable] public class Scenario { public string id; public string bodyId; public string titleKey; public string descriptionKey; public string[] objectives; }
