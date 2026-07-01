// WARNING
//
// This file has been generated automatically by Visual Studio to store outlets and
// actions made in the UI designer. If it is removed, they will be lost.
// Manual changes to this file may not be handled correctly.
//

namespace click_me_btn_1;

[Register("ViewController")]
partial class ViewController
{
    [Outlet]
    AppKit.NSTextField ClickedLabel { get; set; }

    [Action ("ClickedButton:")]
    partial void ClickedButton (AppKit.NSButton sender);

    void ReleaseDesignerOutlets ()
    {
        if (ClickedLabel != null) {
            ClickedLabel.Dispose ();
            ClickedLabel = null;
        }

    }
}