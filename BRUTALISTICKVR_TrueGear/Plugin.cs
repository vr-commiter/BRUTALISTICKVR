using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using HurricaneVR.Framework.Components;
using HurricaneVR.Framework.Core;
using HurricaneVR.Framework.Core.Bags;
using HurricaneVR.Framework.Core.Grabbers;
using HurricaneVR.Framework.Core.Sockets;
using HurricaneVR.Framework.Weapons.Bow;
using HurricaneVR.Framework.Weapons.Guns;
using MyTrueGear;
using System.Collections.Generic;
using UnityEngine;

namespace BRUTALISTICKVR_TrueGear;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BasePlugin
{
    private static TrueGearMod _TrueGear = null;
    internal static new ManualLogSource Log;
    private static bool isTwoHand = false;
    private static float shootTime = 0f;
    private static int leftHandItemID = 0;
    private static int rightHandItemID = 0;

    public override void Load()
    {
        // Plugin startup logic
        Log = base.Log;

        Harmony.CreateAndPatchAll(typeof(Plugin));
        _TrueGear = new TrueGearMod();

        Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }

    public static KeyValuePair<float, float> GetDamageDirection(Transform player, Vector3 hitPoint)
    {
        Vector3 toEnemy = hitPoint - player.position;
        toEnemy.y = 0; // 忽略垂直方向

        if (toEnemy == Vector3.zero)
            return new KeyValuePair<float, float>(0, 0); ; // 敌人与玩家重合时的处理

        Vector3 playerForward = player.forward;
        playerForward.y = 0;
        playerForward.Normalize();
        toEnemy.Normalize();
        // 计算顺时针角度（-180 到 180）
        float clockwiseAngle = Vector3.SignedAngle(playerForward, toEnemy, Vector3.up);
        float counterClockwiseAngle = (360 - clockwiseAngle) % 360;
        float verticalDifference = hitPoint.y - player.position.y;
        return new KeyValuePair<float, float>(counterClockwiseAngle, verticalDifference);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "FireHaptics")]
    private static void HVRGunBase_FireHaptics_Postfix(HVRGunBase __instance)
    {
        shootTime = Time.time;
        string gunName = __instance.name;
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("Shoot");
        if (gunName.Contains("StakeGun") || gunName.Contains("RevolverShotgun") || gunName.Contains("44MagnumFat") || gunName.Contains("Revolver50Cal"))
        {
            if (isTwoHand)
            {
                Log.LogInfo("LeftHandShotgunShoot");
                Log.LogInfo("RightHandShotgunShoot");
                _TrueGear.Play("LeftHandShotgunShoot");
                _TrueGear.Play("RightHandShotgunShoot");
            }
            else if (__instance.Grabbable.IsLeftHandGrabbed)
            {
                Log.LogInfo("LeftHandShotgunShoot");
                _TrueGear.Play("LeftHandShotgunShoot");
            }
            else
            {
                Log.LogInfo("RightHandShotgunShoot");
                _TrueGear.Play("RightHandShotgunShoot");
            }
        }
        else if (gunName.Contains("Mac10") || gunName.Contains("SMG") || gunName.Contains("44MagnumFat") || gunName.Contains("Revolver50Cal"))
        {
            if (isTwoHand)
            {
                Log.LogInfo("LeftHandSMGShoot");
                Log.LogInfo("RightHandSMGShoot");
                _TrueGear.Play("LeftHandSMGShoot");
                _TrueGear.Play("RightHandSMGShoot");
            }
            else if (__instance.Grabbable.IsLeftHandGrabbed)
            {
                Log.LogInfo("LeftHandSMGShoot");
                _TrueGear.Play("LeftHandSMGShoot");
            }
            else
            {
                Log.LogInfo("RightHandSMGShoot");
                _TrueGear.Play("RightHandSMGShoot");
            }
        }
        else if (gunName.Contains("LongDeagle") || gunName.Contains("Minigun") || gunName.Contains("AK47") || gunName.Contains("M16") || gunName.Contains("NailRifle"))
        {
            if (isTwoHand)
            {
                Log.LogInfo("LeftHandRifleShoot");
                Log.LogInfo("RightHandRifleShoot");
                _TrueGear.Play("LeftHandRifleShoot");
                _TrueGear.Play("RightHandRifleShoot");
            }
            else if (__instance.Grabbable.IsLeftHandGrabbed)
            {
                Log.LogInfo("LeftHandRifleShoot");
                _TrueGear.Play("LeftHandRifleShoot");
            }
            else
            {
                Log.LogInfo("RightHandRifleShoot");
                _TrueGear.Play("RightHandRifleShoot");
            }
        }
        else if (gunName.Contains("HuntingRifle") || gunName.Contains("HuntingRifleIronSights") || gunName.Contains("M82 50BMG") || gunName.Contains("M82 100BMG") || gunName.Contains("StakeGun") || gunName.Contains("Cannon"))
        {
            if (isTwoHand)
            {
                Log.LogInfo("LeftHandSniperShoot");
                Log.LogInfo("RightHandSniperShoot");
                _TrueGear.Play("LeftHandSniperShoot");
                _TrueGear.Play("RightHandSniperShoot");
            }
            else if (__instance.Grabbable.IsLeftHandGrabbed)
            {
                Log.LogInfo("LeftHandSniperShoot");
                _TrueGear.Play("LeftHandSniperShoot");
            }
            else
            {
                Log.LogInfo("RightHandSniperShoot");
                _TrueGear.Play("RightHandSniperShoot");
            }
        }
        else
        {
            if (isTwoHand)
            {
                Log.LogInfo("LeftHandPistolShoot");
                Log.LogInfo("RightHandPistolShoot");
                _TrueGear.Play("LeftHandPistolShoot");
                _TrueGear.Play("RightHandPistolShoot");
            }
            else if (__instance.Grabbable.IsLeftHandGrabbed)
            {
                Log.LogInfo("LeftHandPistolShoot");
                _TrueGear.Play("LeftHandPistolShoot");
            }
            else
            {
                Log.LogInfo("RightHandPistolShoot");
                _TrueGear.Play("RightHandPistolShoot");
            }
        }
        Log.LogInfo(__instance.name);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "Recoil")]
    private static void HVRGunBase_Recoil_Postfix(HVRGunBase __instance)
    {
        string gunName = __instance.name;
        if (gunName.Contains("Boomstick") || gunName.Contains("Shorty") || gunName.Contains("SawedOff"))
        {
            shootTime = Time.time;
            if (isTwoHand)
            {
                Log.LogInfo("LeftHandShotgunShoot");
                Log.LogInfo("RightHandShotgunShoot");
                _TrueGear.Play("LeftHandShotgunShoot");
                _TrueGear.Play("RightHandShotgunShoot");
            }
            else if (__instance.Grabbable.IsLeftHandGrabbed)
            {
                Log.LogInfo("LeftHandShotgunShoot");
                _TrueGear.Play("LeftHandShotgunShoot");
            }
            else
            {
                Log.LogInfo("RightHandShotgunShoot");
                _TrueGear.Play("RightHandShotgunShoot");
            }
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRShotgun), "OnFire")]
    private static void HVRShotgun_OnFire_Postfix(HVRShotgun __instance )
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("shotgun");
        if (isTwoHand)
        {
            Log.LogInfo("LeftHandShotgunShoot");
            Log.LogInfo("RightHandShotgunShoot");
            _TrueGear.Play("LeftHandShotgunShoot");
            _TrueGear.Play("RightHandShotgunShoot");
        }
        else if (__instance.Grabbable.IsLeftHandGrabbed)
        {
            Log.LogInfo("LeftHandShotgunShoot");
            _TrueGear.Play("LeftHandShotgunShoot");
        }
        else
        {
            Log.LogInfo("RightHandShotgunShoot");
            _TrueGear.Play("RightHandShotgunShoot");
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "TryChamberRound")]
    private static void HVRGunBase_TryChamberRound_Postfix(HVRGunBase __instance, int activeBarrel)
    {
        if (Time.time - shootTime < 0.5f)
        {
            return;
        }
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("TryChamberRound");
        if (__instance.Grabbable.IsLeftHandGrabbed)
        {
            Log.LogInfo("LeftHandChamber");
            _TrueGear.Play("LeftHandChamber");
        }
        else
        {
            Log.LogInfo("RightHandChamber");
            _TrueGear.Play("RightHandChamber");
        }
        Log.LogInfo(activeBarrel);
        Log.LogInfo(__instance.Grabbable.IsLeftHandGrabbed);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(DoubleGrapplerManager), "TryFireHook")]
    private static void DoubleGrapplerManager_TryFireHook_Postfix(DoubleGrapplerManager __instance )
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("TryFireHook");
        if (__instance.gunGrabbable.IsLeftHandGrabbed)
        {
            Log.LogInfo("LeftHandPistolShoot");
            _TrueGear.Play("LeftHandPistolShoot");
            if (leftHandItemID == rightHandItemID)
            {
                Log.LogInfo("RightHandPistolShoot");
                _TrueGear.Play("RightHandPistolShoot");
            }
        }
        else
        {
            Log.LogInfo("RightHandPistolShoot");
            _TrueGear.Play("RightHandPistolShoot");
            if (leftHandItemID == rightHandItemID)
            {
                Log.LogInfo("LeftHandPistolShoot");
                _TrueGear.Play("LeftHandPistolShoot");
            }
        }
        Log.LogInfo(__instance.gunGrabbable.IsLeftHandGrabbed);
        Log.LogInfo(__instance.gunGrabbable.IsStabbed);
        Log.LogInfo(__instance.gunGrabbable.IsStabbing);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(GrapplingGun), "FireHook")]
    private static void GrapplingGun_FireHook_Postfix(GrapplingGun __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("FireHook");
        if (__instance.gunGrabbable.IsLeftHandGrabbed)
        {
            Log.LogInfo("LeftHandPistolShoot");
            _TrueGear.Play("LeftHandPistolShoot");
            if (leftHandItemID == rightHandItemID)
            {
                Log.LogInfo("RightHandPistolShoot");
                _TrueGear.Play("RightHandPistolShoot");
            }
        }
        else
        {
            Log.LogInfo("RightHandPistolShoot");
            _TrueGear.Play("RightHandPistolShoot");
            if (leftHandItemID == rightHandItemID)
            {
                Log.LogInfo("LeftHandPistolShoot");
                _TrueGear.Play("LeftHandPistolShoot");
            }
        }
        Log.LogInfo(__instance.gunGrabbable.IsLeftHandGrabbed);
        Log.LogInfo(__instance.gunGrabbable.IsStabbed);
        Log.LogInfo(__instance.gunGrabbable.IsStabbing);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "OnStabilizerGrabbed")]
    private static void HVRGunBase_OnStabilizerGrabbed_Postfix(HVRGunBase __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("OnStabilizerGrabbed");
        isTwoHand = true;
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "OnStabilizerReleased")]
    private static void HVRGunBase_OnStabilizerReleased_Postfix(HVRGunBase __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("OnStabilizerReleased");
        isTwoHand = false;
    }


    [HarmonyPostfix, HarmonyPatch(typeof(HVRGrabberBase), "GrabGrabbable")]
    private static void HVRGrabberBase_GrabGrabbable_Postfix(HVRGrabberBase __instance, HVRGrabberBase grabber, HVRGrabbable grabbable, bool raiseEvents)
    {
        if (__instance.IsHoldActive)
        {
            return;
        }
        Log.LogInfo("---------------------------------------------");
        if (__instance.GrabbedTarget.IsLeftHandGrabbed)
        {
            Log.LogInfo("LeftHandGrabItem");
            _TrueGear.Play("LeftHandGrabItem");
            leftHandItemID = grabbable.GetInstanceID();
        }
        else
        {
            Log.LogInfo("RightHandGrabItem");
            _TrueGear.Play("RightHandGrabItem");
            rightHandItemID = grabbable.GetInstanceID();
        }
        Log.LogInfo(grabbable.name);
        if (grabbable.name.Contains("Stabilizer"))
        {
            isTwoHand = true;
        }
        Log.LogInfo(grabbable.GetInstanceID());
        Log.LogInfo(__instance.GrabbedTarget.IsLeftHandGrabbed);
        Log.LogInfo(raiseEvents);
        Log.LogInfo(__instance.IsGrabbing);
        Log.LogInfo(__instance.IsHoldActive);
        try
        {
            Log.LogInfo("---------------------------------------------");
            if (grabbable.transform.parent.parent.name == "InventorySlots" && grabbable.transform.parent.name.Contains("AmmoSlot"))
            {
                if (grabbable.transform.parent.name.Contains("(1)"))
                {
                    Log.LogInfo("RightBellySlotOutputItem");
                    _TrueGear.Play("RightBellySlotOutputItem");
                }
                else
                {
                    Log.LogInfo("LeftBellySlotOutputItem");
                    _TrueGear.Play("LeftBellySlotOutputItem");
                }
                Log.LogInfo(grabbable.transform.parent.name); 
            }
        }
        catch { }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRGrabberBase), "OnReleased")]
    private static void HVRGrabberBase_OnReleased_Postfix(HVRGrabberBase __instance ,HVRGrabbable grabbable )
    {
        isTwoHand = false;
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("OnReleased");
        if (grabbable.IsLeftHandGrabbed)
        {
            leftHandItemID = 0;
        }
        else
        {
            rightHandItemID = 0;
        }
        Log.LogInfo(grabbable.IsLeftHandGrabbed);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRSocket), "PlaySocketedSFX")]
    private static void HVRSocket_PlaySocketedSFX_Postfix(HVRSocket __instance)
    {
        try
        {
            if (__instance.transform.parent.name == "InventorySlots" && __instance.name.Contains("BackpackInventorySlot"))
            {
                Log.LogInfo("---------------------------------------------");
                Log.LogInfo("PlaySocketedSFX");
                if (__instance.name.Contains("(6)"))
                {
                    Log.LogInfo("RightBackSlotInputItem");
                    _TrueGear.Play("RightBackSlotInputItem");
                }
                else if (__instance.name.Contains("(5)"))
                {
                    Log.LogInfo("LeftBackSlotInputItem");
                    _TrueGear.Play("LeftBackSlotInputItem");
                }
                else if (__instance.name.Contains("(4)"))
                {
                    Log.LogInfo("BellySlotInputItem");
                    _TrueGear.Play("BellySlotInputItem");
                }
                else if (__instance.name.Contains("(3)"))
                {
                    Log.LogInfo("LeftBellySlotInputItem");
                    _TrueGear.Play("LeftBellySlotInputItem");
                }
                else if (__instance.name.Contains("(2)"))
                {
                    Log.LogInfo("RightBellySlotInputItem");
                    _TrueGear.Play("RightBellySlotInputItem");
                }
                else if (__instance.name.Contains("(1)"))
                {
                    Log.LogInfo("LeftHipSlotInputItem");
                    _TrueGear.Play("LeftHipSlotInputItem");
                }
                else
                {
                    Log.LogInfo("RightHipSlotInputItem");
                    _TrueGear.Play("RightHipSlotInputItem");
                }
                Log.LogInfo(__instance.name);
            }
        }
        catch { }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(HVRSocket), "PlayUnsocketedSFX")]
    private static void HVRSocket_PlayUnsocketedSFX_Prefix(HVRSocket __instance)
    {
        try
        {
            if (__instance.transform.parent.name == "InventorySlots" && __instance.name.Contains("BackpackInventorySlot"))
            {
                Log.LogInfo("---------------------------------------------");
                Log.LogInfo("PlayUnsocketedSFX");
                if (__instance.name.Contains("(6)"))
                {
                    Log.LogInfo("RightBackSlotOutputItem");
                    _TrueGear.Play("RightBackSlotOutputItem");
                }
                else if (__instance.name.Contains("(5)"))
                {
                    Log.LogInfo("LeftBackSlotOutputItem");
                    _TrueGear.Play("LeftBackSlotOutputItem");
                }
                else if (__instance.name.Contains("(4)"))
                {
                    Log.LogInfo("BellySlotOutputItem");
                    _TrueGear.Play("BellySlotOutputItem");
                }
                else if (__instance.name.Contains("(3)"))
                {
                    Log.LogInfo("LeftBellySlotOutputItem");
                    _TrueGear.Play("LeftBellySlotOutputItem");
                }
                else if (__instance.name.Contains("(2)"))
                {
                    Log.LogInfo("RightBellySlotOutputItem");
                    _TrueGear.Play("RightBellySlotOutputItem");
                }
                else if (__instance.name.Contains("(1)"))
                {
                    Log.LogInfo("LeftHipSlotOutputItem");
                    _TrueGear.Play("LeftHipSlotOutputItem");
                }
                else
                {
                    Log.LogInfo("RightHipSlotOutputItem");
                    _TrueGear.Play("RightHipSlotOutputItem");
                }
                Log.LogInfo(__instance.name);
            }
        }
        catch { }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(PlayerKickManager), "StartKicking")]
    private static void PlayerKickManager_StartKicking_Postfix(PlayerKickManager __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("StartKicking");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(PlayerHealthManager), "PlayerHasDied")]
    private static void PlayerHealthManager_PlayerHasDied_Postfix(PlayerHealthManager __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("PlayerDeath");
        _TrueGear.Play("PlayerDeath");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(PlayerHealthManager), "HitDetected")]
    private static void PlayerHealthManager_HitDetected_Postfix(PlayerHealthManager __instance, PlayerDamageBridge dmgBridge, Collision collision)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("HitDetected");
        var angle = GetDamageDirection(__instance.hexaPlayer.Chest, collision.transform.position);
        Log.LogInfo($"Angle |X :{angle.Key},Y :{angle.Value}");
        _TrueGear.PlayAngle("DefaultDamage",angle.Key,angle.Value);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(PlayerHealthManager), "BittenByZombie")]
    private static void PlayerHealthManager_BittenByZombie_Postfix(PlayerHealthManager __instance, Vector3 worldPoint)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("BittenByZombie");
        var angle = GetDamageDirection(__instance.hexaPlayer.Chest, worldPoint);
        Log.LogInfo($"Angle |X :{angle.Key},Y :{angle.Value}");
        _TrueGear.PlayAngle("DefaultDamage", angle.Key, angle.Value);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(PlayerHealthManager), "HitByBullet")]
    private static void PlayerHealthManager_HitByBullet_Postfix(PlayerHealthManager __instance, Vector3 worldPoint, Vector3 hitNormal)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("HitByBullet");
        var angle = GetDamageDirection(__instance.hexaPlayer.Chest, worldPoint);
        Log.LogInfo($"Angle |X :{angle.Key},Y :{angle.Value}");
        _TrueGear.PlayAngle("DefaultDamage", angle.Key, angle.Value);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(PlayerHealthManager), "HitByZombie")]
    private static void PlayerHealthManager_HitByZombie_Postfix(PlayerHealthManager __instance, Vector3 worldPoint)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("HitByZombie");
        var angle = GetDamageDirection(__instance.hexaPlayer.Chest, worldPoint);
        Log.LogInfo($"Angle |X :{angle.Key},Y :{angle.Value}");
        _TrueGear.PlayAngle("DefaultDamage", angle.Key, angle.Value);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(WoundPainter), "OnCollisionEnter")]
    private static void WoundPainter_OnCollisionEnter_Postfix(WoundPainter __instance, Collision collision)
    {
        try
        {
            if (collision.impulse.magnitude <= 0f)
            {
                return;
            }
            if (!__instance.grabbable.IsHandGrabbed)
            {
                return;
            }
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("OnCollisionEnter");
            if (__instance.grabbable.IsLeftHandGrabbed)
            {
                Log.LogInfo("LeftHandMeleeHit");
                _TrueGear.Play("LeftHandMeleeHit");
                if (leftHandItemID != 0 && leftHandItemID == rightHandItemID)
                {
                    Log.LogInfo("RightHandMeleeHit");
                    _TrueGear.Play("RightHandMeleeHit");
                }
            }
            else
            {
                Log.LogInfo("RightHandMeleeHit");
                _TrueGear.Play("RightHandMeleeHit");
                if (leftHandItemID != 0 && leftHandItemID == rightHandItemID)
                {
                    Log.LogInfo("LeftHandMeleeHit");
                    _TrueGear.Play("LeftHandMeleeHit");
                }
            }
            Log.LogInfo(__instance.name);
            Log.LogInfo(collision.gameObject.name);
            Log.LogInfo(collision.impulse.magnitude);
            Log.LogInfo(__instance.grabbable.IsLeftHandGrabbed);
            Log.LogInfo(__instance.grabbable.IsHandGrabbed);
        }
        catch { }        
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRHandImpactHaptics), "Vibrate")]
    private static void HVRHandImpactHaptics_Vibrate_Postfix(HVRHandImpactHaptics __instance, float duration, float amplitude, float frequency)
    {
        Log.LogInfo("---------------------------------------------");
        if (duration == 0.25f && amplitude == 1f && frequency == 150f)
        {
            if (Time.time - shootTime < 0.5f)
            {
                return;
            }
            if (__instance.Hand.Controller.Side == HurricaneVR.Framework.Shared.HVRHandSide.Left)
            {
                Log.LogInfo("LeftHandMeleeHit");
                _TrueGear.Play("LeftHandMeleeHit");
            }
            else
            {
                Log.LogInfo("RightHandMeleeHit");
                _TrueGear.Play("RightHandMeleeHit");
            }
        }
        else
        {
            if (__instance.Hand.Controller.Side == HurricaneVR.Framework.Shared.HVRHandSide.Left)
            {
                Log.LogInfo("LeftHandVibrate");
                _TrueGear.Play("LeftHandVibrate");
            }
            else
            {
                Log.LogInfo("RightHandVibrate");
                _TrueGear.Play("RightHandVibrate");
            }
        }
        Log.LogInfo(duration);
        Log.LogInfo(amplitude);
        Log.LogInfo(frequency);
        Log.LogInfo(__instance.Hand.Controller.Side);
    }




}
