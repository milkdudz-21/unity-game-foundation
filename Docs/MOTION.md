# Movement, animation and collision audit

No character or world mechanics were supplied. The empty scene requires no Animator, gameplay colliders or network simulation. This conditional inventory is a design gate for the first approved slice.

| Capability | Presentation | Authoritative contact |
|---|---|---|
| Walk, run, strafe, start, brake, pivot | In-place humanoid Animator, local velocity 2D blend tree, acceleration and yaw transitions | Fixed tick capsule motor, step, slope and ground casts |
| Jump, fall, land, climb, vault | Air state by vertical speed and ground flag, traversal alignment via IK | Validate clearance and anchor path on server. Reject blocked exit |
| Attack, interact, equip | Masked upper body, additive recoil, hand constraints | Trigger proximity plus range and line of sight. Sweep attack primitives through active ticks |
| Speech and expressions | Face blend shapes, visemes from localized audio, Playables for staged dialogue | Dialogue state IDs, no bone-driven rules |
| Vehicles, mechanical doors, platforms | Generic rig, wheel rotation, interpolated hinges and supports | Compound rigidbodies, kinematic paths, rider support delta, swept closing volume |
| Impacts, debris, cloth and secondary motion | Pooled particles, camera impulse, spring accessories and local ragdoll | Simplified props. Cosmetic bodies excluded from damage and movement |

## Order and ownership

Sample device input per frame. At each server tick validate sequence, advance platforms, apply support delta and integrate a kinematic capsule. Choose one motor per actor, a CharacterController or a Rigidbody with CapsuleCollider. Never double-stack bodies. Resolve initial overlaps with bounded ComputePenetration iterations and retain the last valid pose. Slide against normals, constrain step height and slope angle. Synchronize transform edits before queries. Simulate physics once per step. Collect contacts and validate hit windows before publishing snapshots. Clients predict their own inputs and replay unacknowledged steps on correction. Interpolate remote poses. PhysX cross-machine determinism is not assumed.

Use blocking World/Actor/Prop layers. Interaction triggers query Actor only. Hurtbox primitives follow server pose proxies. Attack queries include Hurtbox and World, exclude self, allies where applicable and decoration. Explicitly include triggers only for intended queries. Camera aim ray picks a point, then sweep from muzzle to that point to prevent shooting through cover. Sweep previous-to-current weapon samples, subdivide large arcs and sphere-cast projectiles. Use continuous collision detection selectively on fast physical bodies. Validate timestamp, ownership, reach, occlusion and target before HitWindow.Accept. One instance per action window, one target acceptance on [start,end). Retire at end. The layer matrix and motor are pending.

Prefer boxes, spheres, capsules and compact compounds. Use convex dynamic hulls only after measuring shape error. Reserve non-convex MeshCollider for justified static terrain. Never derive damage from rendered mesh or animated bones. Activate pooled ragdolls only on approved impacts, disable the motor first, sleep after settling and reclaim distant bodies. Cloth has no gameplay collision.

## Presentation and acceptance

Feed speed, direction, turn, grounded, action ID and tick phase to Animator after prediction. Keep root motion cosmetic or bake validated tick displacement. Apply Animation Rigging feet, hands and gaze after poses, camera in LateUpdate. Clip markers trigger surface footsteps, swishes and particles. Match confirmed collision IDs to impact sound, particles, camera feedback and optional vibration once. Suppress replay duplicates and respect reduced motion. Never grant hits from a client animation event.

Require avatar mapping, bind-pose validation, scale, loop seams, contact markers, per-language face timing and root drift review. Group clips by leased character and action set. Profile CPU, skinning, allocations and memory at agreed crowd counts. Cull distant rigs and budget active IK, particles and ragdolls before content approval.

Contact.cs tests synthetic casts at three step sizes, a marker, slope normals, stairs, corners, moving blockers, depenetration and repeated hits. It does not establish motor behavior. Add recorded-input Play Mode runs for actual stair climbing, wall sliding, platform carry, crush prevention, animation contact tolerance, replay, misprediction and pooled sleep once actors exist.
