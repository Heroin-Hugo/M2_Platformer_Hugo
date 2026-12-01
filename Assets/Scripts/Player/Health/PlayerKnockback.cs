using System.Collections;
using UnityEngine;

public class PlayerKnockback : MonoBehaviour
{
    public void DealKnockback(Vector2 _knockbackAngle, float _knockbackForce, float _movementDisableDuration) => StartCoroutine(DoKnockback(_knockbackAngle, _knockbackForce, _movementDisableDuration));
    IEnumerator DoKnockback(Vector2 _angle, float _force, float _disableDuration)
    {
        var movementScript = GameManager.instance.movement;

        movementScript.enabled = false;
        movementScript.rb.AddForce(_angle * _force, ForceMode2D.Impulse);

        yield return new WaitForSeconds(_disableDuration);

        movementScript.enabled = true;
    }
}
