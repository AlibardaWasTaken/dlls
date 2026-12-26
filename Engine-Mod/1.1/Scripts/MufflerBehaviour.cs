using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Mod
{
    public class MufflerBehaviour : MonoBehaviour
    {
        public ParticleSystem smoke;
        public List<EngineBehaviour> connectedEngines = new List<EngineBehaviour>();
        void Start()
        {
            if(!smoke) smoke = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.GetComponent<ParticleMachineBehaviour>().SmokeParticles, transform);

            smoke.transform.localPosition = new Vector2(-0.2527f, -0.369f);
            smoke.transform.rotation = Quaternion.Euler(0, 0, 45);

            smoke.playbackSpeed *= 3f;
            smoke.startLifetime /= 2;
            smoke.gravityModifier /= 3f;
            smoke.startColor = new Color(0.051f, 0.0315f, 0.0315f, 0.1f);
        }
        public void FixedUpdate()
        {
            connectedEngines.RemoveAll(engine => engine == null);
            if (connectedEngines.Any(item => item.isRunning)) smoke.Play();
            else smoke.Stop();
        }
    }
}
