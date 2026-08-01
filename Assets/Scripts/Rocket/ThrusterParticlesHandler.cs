using UnityEngine;

public class ThrusterParticlesHandler : MonoBehaviour
{
    public ParticleSystem LeftThruster;
    public ParticleSystem RightThruster;

    public RocketMovement Movement;

    private bool LeftThrusterActive;
    private bool RightThrusterActive;

    private void OnEnable()
    {
        Movement.OnLeftInputStarted += TurnOnLeftThruster;
        Movement.OnLeftInputFinished += TurnOffLeftThruster;
        Movement.OnRightInputStarted += TurnOnRightThruster;
        Movement.OnRightInputFinished += TurnOffRightThruster;

        Movement.OnRocketCanMoveUpdated += UpdateCanMove;
    }

    private void OnDisable()
    {
        Movement.OnLeftInputStarted -= TurnOnLeftThruster;
        Movement.OnLeftInputFinished -= TurnOffLeftThruster;
        Movement.OnRightInputStarted -= TurnOnRightThruster;
        Movement.OnRightInputFinished -= TurnOffRightThruster;

        Movement.OnRocketCanMoveUpdated -= UpdateCanMove;
    }

    public void UpdateCanMove(bool canMove)
    {
        if (canMove)
        {
            if (RightThrusterActive)
            {
                RightThruster.Play();
            }
            else
            {
                RightThruster.Stop();
            }

            if (LeftThrusterActive)
            {
                LeftThruster.Play();
            }
            else
            {
                LeftThruster.Stop();
            }
        }
        else
        {
            RightThruster.Stop();
            LeftThruster.Stop();
        }
    }

    public void TurnOnLeftThruster()
    {
        if (Movement.RocketCanMove)
        {
            LeftThruster.Play();
        }

        LeftThrusterActive = true;
    }

    public void TurnOffLeftThruster()
    {
        LeftThruster.Stop();
        LeftThrusterActive = false;
    }

    public void TurnOnRightThruster()
    {
        if (Movement.RocketCanMove)
        {
            RightThruster.Play();
        }

        RightThrusterActive = true;
    }

    public void TurnOffRightThruster()
    {
        RightThruster.Stop();
        RightThrusterActive = false;
    }
}
