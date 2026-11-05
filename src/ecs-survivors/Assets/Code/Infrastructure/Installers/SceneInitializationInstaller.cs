using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Code.Infrastructure.Installers
{
  public class SceneInitializationInstaller : MonoInstaller
  {
    public List<MonoBehaviour> Initializers;
  }
}
