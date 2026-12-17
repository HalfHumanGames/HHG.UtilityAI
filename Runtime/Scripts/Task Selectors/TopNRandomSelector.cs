using HHG.Common.Runtime;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HHG.UtilityAI.Runtime
{
    public class TopNRandomSelector<TContext> : ITaskSelector<TContext>
    {
        private readonly int topN;
        private readonly System.Func<float> random;

        public TopNRandomSelector(int topN = 3, System.Func<float> random = null)
        {
            this.topN = Mathf.Max(topN, 1);
            this.random = random ?? (() => Random.value);
        }

        public Task<TContext> Select(Dictionary<Task<TContext>, float> scoredTasks)
        {
            if (scoredTasks.Count == 0) return null;

            List<KeyValuePair<Task<TContext>, float>> topTasks = scoredTasks.OrderByDescending(kv => kv.Value).Take(topN).ToList();

            return topTasks.GetRandom(random).Key;
        }
    }
}