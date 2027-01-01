# Adding a system

For example, add a plain price calculator to Gameplay/Economy. Give it immutable inputs, explicit rounding and a result carrying invariant currency and item IDs. Test boundary amounts in Edit Mode. Let the server authorize purchases. A view formats the result through the locale and listens for committed changes.

Add only necessary asmdef references. Wire constructor dependencies at composition time. Pair every subscription and asset load with teardown. Cover a scene switch and late completion in Play Mode. Run Tools/verify.ps1 and update the decision table and changelog. Do not implement this example until the design is approved.
