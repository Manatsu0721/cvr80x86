using UdonSharp;
using UnityEngine;

// Minimal keyboard driver for rvc:
// collects typed characters (desktop Input.inputString) into a queue and
// feeds them to the VM through the _UdonUARTInChar / _UdonUARTInTag uniforms.
public class KeyboardManager2 : UdonSharpBehaviour
{
    public Material vm_mat;
    public string queue = "";
    public int queueLimit = 64;

    void Update()
    {
        string s = Input.inputString;
        if (s != null && s.Length > 0)
        {
            queue += s;
            if (queue.Length > queueLimit)
            {
                queue = queue.Substring(queue.Length - queueLimit);
            }
        }
    }

    public void CharToVM()
    {
        if (queue.Length == 0) return;

        char c = queue[0];
        queue = queue.Substring(1);

        int tag = vm_mat.GetInt("_UdonUARTInTag");
        vm_mat.SetInt("_UdonUARTInChar", (int)c);
        vm_mat.SetInt("_UdonUARTInTag", tag + 1);
    }
}
