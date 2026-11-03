using RimWorld;
using UnityEngine;
using VEF.Abilities;
using Verse.Sound;

namespace MatrixRimloaded;

public class USH_JumpingPawn : AbilityPawnFlyer
{
    protected override void DrawAt(Vector3 drawLoc, bool flip = false)
    {
    }

    protected override void RespawnPawn()
    {
        var flyingPawn = FlyingPawn;
        base.RespawnPawn();
        USH_DefOf.USH_JumpOfFaith_Land.PlayOneShot(flyingPawn);
        FleckMaker.ThrowSmoke(flyingPawn.DrawPos, flyingPawn.Map, 1f);
        FleckMaker.ThrowDustPuffThick(flyingPawn.DrawPos, flyingPawn.Map, 2f, new Color(1f, 1f, 1f, 2.5f));
    }
}