using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HHG.UtilityAI.Runtime
{
    public class RandomWeightedSelector<TContext> : ITaskSelector<TContext>
    {
        private readonly System.Func<float> random;

        public RandomWeightedSelector(System.Func<float> random = null)
        {
            this.random = random ?? (() => Random.value);
        }

        public Task<TContext> Select(Dictionary<Task<TContext>, float> scoredTasks)
        {
            float total = scoredTasks.Sum(kv => kv.Value);

            if (total <= 0f) return null;

            float roll = random() * total;
            float cumulative = 0f;

            foreach (var kv in scoredTasks.OrderByDescending(k => k.Value))
            {
                cumulative += kv.Value;

                if (roll <= cumulative) return kv.Key;
            }

            return scoredTasks.OrderByDescending(k => k.Value).FirstOrDefault().Key;
        }
    }
}