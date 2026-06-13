using UnityEngine;

public class LanzamientoPersonaje : MonoBehaviour
{
    public ParticleSystem estelaParticulas;
    private Rigidbody rb; // O Rigidbody2D si tu juego es 2D

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Llama a este método en el momento exacto en que la resortera suelta al personaje
    public void Lanzar()
    {
        // Aquí va tu código actual que aplica fuerza al personaje...
        // rb.AddForce(direcion * fuerza, ForceMode.Impulse);

        // Activamos las partículas
        if (estelaParticulas != null)
        {
            estelaParticulas.Play();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // Cuando el personaje choque contra el suelo o un objetivo, detenemos la estela
        if (estelaParticulas != null && estelaParticulas.isPlaying)
        {
            estelaParticulas.Stop();
        }
    }
}