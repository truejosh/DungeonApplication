using System;
using System.IO;
using System.Reflection;
using System.Collections;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using NUnit.Framework;

public class PlayTests {
 [UnityTest] public IEnumerator PlayAndSave(){
    var type=Type.GetType("Run, Assembly-CSharp");
    var gameType=Type.GetType("Game, Assembly-CSharp");
    var path=type.GetField("path");
    var original=path.GetValue(null);
    path.SetValue(null,Path.Combine(Application.temporaryCachePath,"DuskvaultTests",Guid.NewGuid()+".xml"));
    try{
        yield return SceneManager.LoadSceneAsync("Duskvault");
        yield return null;
        var game=GameObject.Find("Duskvault").GetComponent(gameType);
        var flags=BindingFlags.NonPublic|BindingFlags.Instance;
        Assert.AreEqual(8,((IDictionary)gameType.GetField("sounds",flags).GetValue(game)).Count);
        foreach(int id in (int[])type.GetField("enemies").GetValue(null))
            Assert.Greater((int)gameType.GetMethod("BossTint",flags).Invoke(game,new object[]{id}),0);
        gameType.GetMethod("BeginRun",flags).Invoke(game,null);
        yield return null;
        var run=gameType.GetField("r",flags).GetValue(game);
        type.GetMethod("Drink").Invoke(run,new object[]{1});
        gameType.GetMethod("Swing",flags).Invoke(game,new object[]{false,false});
        yield return null;
        var saved=type.GetMethod("Load").Invoke(null,null);
        Assert.NotNull(saved);
        Assert.AreEqual(1,type.GetField("turn").GetValue(saved));
        Assert.That((int)type.GetField("energy").GetValue(saved),Is.EqualTo(3).Or.EqualTo(5));
        Assert.IsTrue((bool)type.GetField("hit").GetValue(saved));
        Assert.Less((int)type.GetField("bhp").GetValue(saved),(int)type.GetField("bmax").GetValue(saved));
        Assert.AreEqual(17,((int[])type.GetField("order").GetValue(run)).Length);
        Assert.AreEqual(false,gameType.GetField("journal",flags).GetValue(game));
        for(int i=0;i<9;i++){type.GetField("sight").SetValue(run,true);type.GetMethod("Attack").Invoke(run,new object[]{false,false});}
        yield return null;
    }finally{path.SetValue(null,original);}
 }
}






