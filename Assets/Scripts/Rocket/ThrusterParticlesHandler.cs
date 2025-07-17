using UnityEngine;

public class ThrusterParticlesHandler : MonoBehaviour
{
    public ParticleSystem LeftThruster;
    public ParticleSystem RightThruster;

    public RocketMovement Movement;

    private void OnEnable()
    {
        Movement.OnLeftInputStarted += TurnOnLeftThruster;
        Movement.OnLeftInputFinished += TurnOffLeftThruster;
        Movement.OnRightInputStarted += TurnOnRightThruster;
        Movement.OnRightInputFinished += TurnOffRightThruster;
    }

    private void OnDisable()
    {
        Movement.OnLeftInputStarted -= TurnOnLeftThruster;
        Movement.OnLeftInputFinished -= TurnOffLeftThruster;
        Movement.OnRightInputStarted -= TurnOnRightThruster;
        Movement.OnRightInputFinished -= TurnOffRightThruster;
    }

    public void TurnOnLeftThruster()
    {
        LeftThruster.Play();
    }

    public void TurnOffLeftThruster()
    {
        LeftThruster.Stop();
    }

    public void TurnOnRightThruster()
    {
        RightThruster.Play();
    }

    public void TurnOffRightThruster()
    {
        RightThruster.Stop();
    }
}
