using HHG.Common.Runtime;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HHG.UtilityAI.Runtime
{
    public class EpsilonGreedySelector<TContext> : ITaskSelector<TContext>
    {
        private readonly float epsilon;
        private readonly System.Func<float> random;

        public EpsilonGreedySelector(float epsilon = 0.2f, System.Func<float> random = null)
        {
            this.epsilon = epsilon;
            this.random = random ?? (() => Random.value);
        }

        public Task<TContext> Select(Dictionary<Task<TContext>, float> scoredTasks)
        {
            if (scoredTasks.Count == 0) return null;

            float roll = random();

            if (roll < epsilon)
            {
                return scoredTasks.Keys.ToList().GetRandom(random);
            }

            return scoredTasks.OrderByDescending(kv => kv.Value).FirstOrDefault().Key;
        }
    }
}