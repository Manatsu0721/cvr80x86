using UdonSharp;
using UnityEngine;

// Minimal smoke-test driver for the imported rvc shader/CRT assets.
// Mirrors the relevant parts of NixControl + NixProgramLoader without UI/Dial/Debug wiring.
public class RvcTestController : UdonSharpBehaviour
{
    public CustomRenderTexture CRT;
    public Material vm_mat;

    public Texture2D TexR, TexG, TexB, TexA;

    public int ticks = 256;
    public int initFrames = 2;

    private int frame = 0;
    private bool initialized = false;

    void Start()
    {
        if (CRT == null || vm_mat == null) return;

        vm_mat.SetTexture("_Data_RAM_R", TexR);
        vm_mat.SetTexture("_Data_RAM_G", TexG);
        vm_mat.SetTexture("_Data_RAM_B", TexB);
        vm_mat.SetTexture("_Data_RAM_A", TexA);

        vm_mat.SetInt("_Ticks", ticks);
        vm_mat.SetInt("_TicksDivisor", 1);
        vm_mat.SetInt("_DoTick", 0);
        vm_mat.SetFloat("_Init", 1);
        vm_mat.SetFloat("_InitRaw", 0);
        vm_mat.SetInt("_UdonUARTInChar", 0);
        vm_mat.SetInt("_UdonUARTInTag", 0);

        CRT.updateMode = CustomRenderTextureUpdateMode.Realtime;

        frame = 0;
        initialized = true;
    }

    void Update()
    {
        if (!initialized) return;

        frame++;

        if (frame == initFrames)
        {
            vm_mat.SetFloat("_Init", 0);
            Debug.Log("[RvcTest] init done, ticks=" + ticks);
        }
    }
}
