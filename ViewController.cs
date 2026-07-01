using ObjCRuntime;

namespace click_me_btn_1;

public partial class ViewController : NSViewController
{
    private int numberOfTimesClicked = 0;
    
    protected ViewController(NativeHandle handle) : base(handle)
    {
        // This constructor is required if the view controller is loaded from a xib or a storyboard.
        // Do not put any initialization here, use ViewDidLoad instead.
    }

    public override void ViewDidLoad()
    {
        base.ViewDidLoad();

        // Do any additional setup after loading the view.
        //Set the initial for the label
        ClickedLabel.StringValue = "Button has not been clicked yet";
    }
    
    partial void ClickedButton(AppKit.NSButton sender) 
    {
        // Update counter and label
        ClickedLabel.StringValue = string.Format("The button has been clicked {0} time{1}.",++numberOfTimesClicked, (numberOfTimesClicked < 2) ? "" : "s");
    }
}