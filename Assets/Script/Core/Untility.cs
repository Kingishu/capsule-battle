using System.Collections;
using System.Collections.Generic;


public static class Untility
{
    public static T[] Shuffle<T>(T[] array,int seed)
    {
        System.Random random=new System.Random(seed);

        for (int i = 0; i<array.Length-1; i++)
        {
            int randormIndex = random.Next(i,array.Length);
            (array[randormIndex], array[i]) = (array[i], array[randormIndex]);
        }
        return array;
    }
}
