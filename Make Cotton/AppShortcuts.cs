using Make_Cotton;
using MakeCotton.Infrastructure;
using System;
using System.Windows.Forms;

public class AppShortcuts : IDisposable
{
    private readonly GlobalKeyboardHook _hook;

    public AppShortcuts()
    {
        _hook = new GlobalKeyboardHook();
        _hook.KeyDown += Hook_KeyDown;
    }

    public void Start() => _hook.Install();

    static LoginForm instance_login;

    private void Hook_KeyDown(object sender, KeyInterceptEventArgs e)
    {
        var instance_popup = Form1.instance_popup;

        // --- atalho P: iniciar captura por parâmetro ---
        if (e.Key == Keys.P)
        {
            if (!Form1.Instance.alreadyOnScreen)
            {
                Form1.Instance.porWhat = "porParam";
                Form1.Instance.BeginInvoke(new Action(() =>
                instance_popup.iniciarCaptura_Click(Form1.Instance.iniciarCaptura, EventArgs.Empty)));
            }
            e.Suppress = true;
            return; // já tratado, não precisa checar o resto
        }

        // --- atalhos por parâmetro: E, A, C, M, S ---
        if (AnalisePopUp.analiseOn && instance_popup != null && !instance_popup.IsDisposed)
        {
            Control botaoAlvo = e.Key switch
            {
                Keys.E => instance_popup.elgButton,
                Keys.A => instance_popup.areaButton,
                Keys.C => instance_popup.countButton,
                Keys.M => instance_popup.matButton,
                Keys.S => instance_popup.sfiButton,
                _ => null
            };

            if (botaoAlvo != null)
            {
                Form1.chamarTecla(botaoAlvo);
                e.Suppress = true;
                return;
            }
        }

        // --- Enter: comportamento depende do modo ativo ---
        if (e.Key == Keys.Enter)
        {
            if (AnalisePopUp.analiseOn)
            {
                if (AnalisePopUp.modoDeCaptura)
                    _ = Form1.Instance.ExecutarCapturaRepetidaAsync();
                else
                    Form1.calculoIndividualModoCaptura();

                e.Suppress = true;
            }
            else if (Form1.porEtiqueta)
            {
                _ = Form1.Instance.CalculoPorEtiquetaEnfileirado();
                e.Suppress = true;
            }
            else if (instance_popup != null && !instance_popup.IsDisposed)
            {
                // seu primeiro bloco de Enter, sem gate nenhum
                instance_popup.iniciarCaptura_Click(instance_popup.iniciarCaptura, EventArgs.Empty);
                e.Suppress = true;
            }
        }
    }

    public void Dispose() => _hook.Dispose();
}