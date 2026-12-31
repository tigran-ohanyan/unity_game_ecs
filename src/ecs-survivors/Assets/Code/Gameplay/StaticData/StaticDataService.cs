using System;
using System.Collections.Generic;
using System.Linq;
using Code.Gameplay.Features.Abilities;
using Code.Gameplay.Features.Abilities.Configs;
using Code.Gameplay.Features.Enchants;
using UnityEngine;

namespace Code.Gameplay.StaticData
{
  public class StaticDataService : IStaticDataService
  {
    private Dictionary<AbilityId, AbilityConfig> _abilityById;
    private Dictionary<EnchantTypeId, EnchantConfig> _enchantById;
    

    public void LoadAll()
    {
      LoadAbilitys();
      LoadEnchant();
    }

    public AbilityConfig GetAbilityCofnig(AbilityId abilityId)
    {
      if (_abilityById.TryGetValue(abilityId, out var config))
      {
        return config;
      }
      
      throw new Exception($"Abilities not found - {abilityId}");
    }

    public AbilityLevel GetAbilityLevel(AbilityId abilityId, int level)
    {
      AbilityConfig config = GetAbilityCofnig(abilityId);
      
      if(config.Levels.Count < level)
        level = config.Levels.Count;
      
      return config.Levels[level - 1];
    }
    
    public EnchantConfig GetEnchantConfig(EnchantTypeId enchantTypeId)
    {
      if (_enchantById.TryGetValue(enchantTypeId, out var config))
        return config;
      
      throw new Exception($"Enchants not found - {enchantTypeId}");
    }

    private void LoadAbilitys()
    {
      _abilityById = Resources.LoadAll<AbilityConfig>("Configs/Abilities").ToDictionary(x=> x.AbilityId, x=> x);
    }

    private void LoadEnchant()
    {
      _enchantById = Resources.LoadAll<EnchantConfig>("Configs/Enchants").ToDictionary(x=> x.TypeId, x=> x);
    }
  }
}