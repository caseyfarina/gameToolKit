using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Standard Inspector plus the "Called by" list, for EGTK components with no custom editor.
///
/// Components are listed one by one so that Inspectors for students' own scripts, and for other
/// packages, are left alone. Add new components at the bottom of this file unless they have a
/// custom editor, in which case that editor calls EGTKCalledBy.Draw(this). CalledByTests fails
/// if one is missed.
/// </summary>
public abstract class EGTKDefaultEditor : Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        var root = new VisualElement();
        InspectorElement.FillDefaultInspector(root, serializedObject, this);

        var calledBy = new IMGUIContainer(() => EGTKCalledBy.Draw(this));
        calledBy.schedule.Execute(() =>
        {
            if (Application.isPlaying) calledBy.MarkDirtyLayout();
        }).Every(250);
        root.Add(calledBy);
        return root;
    }

    // Used when another editor draws this one with IMGUI.
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EGTKCalledBy.Draw(this);
    }
}

// Unity allows one CustomEditor attribute per class, so each component needs its own.
[CustomEditor(typeof(ActionAnimateTransform)), CanEditMultipleObjects] internal class ActionAnimateTransformDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionAutoSpawner)), CanEditMultipleObjects] internal class ActionAutoSpawnerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionBlinkDecal)), CanEditMultipleObjects] internal class ActionBlinkDecalDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionBlinkDecalOptimized)), CanEditMultipleObjects] internal class ActionBlinkDecalOptimizedDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionDestroyObject)), CanEditMultipleObjects] internal class ActionDestroyObjectDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionEmissionAnimation)), CanEditMultipleObjects] internal class ActionEmissionAnimationDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionEventSequencer)), CanEditMultipleObjects] internal class ActionEventSequencerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionPlayCharacterEmoteAnimation)), CanEditMultipleObjects] internal class ActionPlayCharacterEmoteAnimationDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionRespawnPlayer)), CanEditMultipleObjects] internal class ActionRespawnPlayerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionRestartScene)), CanEditMultipleObjects] internal class ActionRestartSceneDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionSpawnObject)), CanEditMultipleObjects] internal class ActionSpawnObjectDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionSpawnProjectile)), CanEditMultipleObjects] internal class ActionSpawnProjectileDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionTeleportToTransform)), CanEditMultipleObjects] internal class ActionTeleportToTransformDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionToggle)), CanEditMultipleObjects] internal class ActionToggleDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ActionTriggerAnimatorParameter)), CanEditMultipleObjects] internal class ActionTriggerAnimatorParameterDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(applicationFPSLimiting)), CanEditMultipleObjects] internal class applicationFPSLimitingDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(CharacterControllerCC)), CanEditMultipleObjects] internal class CharacterControllerCCDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(CharacterControllerFP)), CanEditMultipleObjects] internal class CharacterControllerFPDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(CharacterPushRigidBody)), CanEditMultipleObjects] internal class CharacterPushRigidBodyDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(DialogueUIController)), CanEditMultipleObjects] internal class DialogueUIControllerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(EnemyControllerCC)), CanEditMultipleObjects] internal class EnemyControllerCCDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(FadeInFromBlackOnRestart)), CanEditMultipleObjects] internal class FadeInFromBlackOnRestartDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(GameAudioManager)), CanEditMultipleObjects] internal class GameAudioManagerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(GameCameraManager)), CanEditMultipleObjects] internal class GameCameraManagerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(GameCheckpointManager)), CanEditMultipleObjects] internal class GameCheckpointManagerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(GameSceneManager)), CanEditMultipleObjects] internal class GameSceneManagerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(GameStateManager)), CanEditMultipleObjects] internal class GameStateManagerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(GameUIManager)), CanEditMultipleObjects] internal class GameUIManagerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(InputActionEvent)), CanEditMultipleObjects] internal class InputActionEventDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(InputCheckpointZone)), CanEditMultipleObjects] internal class InputCheckpointZoneDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(InputCollisionEnter)), CanEditMultipleObjects] internal class InputCollisionEnterDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(InputKeyCountdown)), CanEditMultipleObjects] internal class InputKeyCountdownDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(InputKeyPress)), CanEditMultipleObjects] internal class InputKeyPressDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(InputQuitGame)), CanEditMultipleObjects] internal class InputQuitGameDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(InputTriggerZone)), CanEditMultipleObjects] internal class InputTriggerZoneDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(lockMouseCursorToDisplay)), CanEditMultipleObjects] internal class lockMouseCursorToDisplayDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ObjectAttractor)), CanEditMultipleObjects] internal class ObjectAttractorDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(PhysicsBallPlayerController)), CanEditMultipleObjects] internal class PhysicsBallPlayerControllerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(PhysicsBumper)), CanEditMultipleObjects] internal class PhysicsBumperDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(PhysicsBumper2D)), CanEditMultipleObjects] internal class PhysicsBumper2DDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(PhysicsCharacterController)), CanEditMultipleObjects] internal class PhysicsCharacterControllerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(PhysicsEnemyController)), CanEditMultipleObjects] internal class PhysicsEnemyControllerDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(PhysicsForceZone2D)), CanEditMultipleObjects] internal class PhysicsForceZone2DDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(PhysicsPlatformStick)), CanEditMultipleObjects] internal class PhysicsPlatformStickDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(PhysicsPlatformStick2D)), CanEditMultipleObjects] internal class PhysicsPlatformStick2DDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(ProjectileVelocity)), CanEditMultipleObjects] internal class ProjectileVelocityDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(SpawnPoint)), CanEditMultipleObjects] internal class SpawnPointDefaultEditor : EGTKDefaultEditor { }
[CustomEditor(typeof(StopMotionPostProcess)), CanEditMultipleObjects] internal class StopMotionPostProcessDefaultEditor : EGTKDefaultEditor { }
