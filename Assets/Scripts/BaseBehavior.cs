using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseBehavior : MonoBehaviour
{
    /// <summary>
    /// 游戏启动初始化，在GameManager中启动初始化
    /// </summary>
    //public virtual void InitStartValue() {
    //        //Log.Debug("--InitStartValue >>" + gameObject.name);
    //}

    public void Invoke(System.Action action, float delay)
    {
        StartCoroutine(DelayInvoke(action, delay));
    }

    IEnumerator DelayInvoke(System.Action action, float delay)
    {
        yield return new WaitForSeconds(delay);
        action?.Invoke();
    }
}
