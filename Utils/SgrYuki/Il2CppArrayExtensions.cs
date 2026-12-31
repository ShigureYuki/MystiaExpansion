using System;
using System.Linq;
using Il2CppSystem.Linq;

namespace SgrYuki.Utils;

public static class Il2CppArrayExtensions
{
    public static Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<T> ToIl2CppReferenceArray<T>
        (this Il2CppSystem.Collections.Generic.IEnumerable<T> enumerable)
        where T : Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase
    {
        return enumerable.ToArray().ToIl2CppReferenceArray();
    }
    public static Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<T> ToIl2CppReferenceArray<T>
        (this System.Collections.Generic.IEnumerable<T> source)
        where T : Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase
    {
        return new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<T>(source.ToArray());
    }

    extension<T>(Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<T> array) where T : Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase
    {
        public void AddLast(T value, out Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<T> newArray)
        {
            newArray = array.Append(value).ToIl2CppReferenceArray();
        }

        public void AddFirst(T value, out Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<T> newArray)
        {
            newArray = array.Prepend(value).ToIl2CppReferenceArray();
        }

        public void RemoveLast(out Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<T> newArray)
        {
            newArray = array.SkipLast(1).ToIl2CppReferenceArray();
        }

        public Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<T> Copy()
        {
            if (array == null) return null;
            var newArray = new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<T>(array.Length);
            for (int i = 0; i < array.Length; i++)
            {
                newArray[i] = array[i];
            }
            return newArray;
        }
        public Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<T> Shuffle()
        {
            return array.ToList().Shuffle().ToIl2CppReferenceArray();
        }

        public string DumpElements(Func<T, string> toStringFunc = null, string separator = ", ") => ContainerExtensions.DumpElements(array, toStringFunc, separator);
    }

}
