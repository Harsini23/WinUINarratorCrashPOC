using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;

namespace WinUITestCrash.chatUtil
{
    public static class ChatConverterUtil
    {
        public static UIElement GetChatMsg(string chatMsg)
        {
            return GetFormattedMessage(chatMsg);
        }

        public static UIElement GetFormattedMessage(string inputMessage)
        {
            if (string.IsNullOrEmpty(inputMessage))
            {
                return new TextBlock();
            }
            var rtBlock = new RichTextBlock
            {
                FontSize = 14,
                MaxLines =  1 ,
                TextTrimming =  TextTrimming.CharacterEllipsis ,
                IsTextSelectionEnabled = false
            };
            var para = new Paragraph();
            Run run = new Run();
            run.Text = inputMessage;
            para.Inlines.Add(run);
            para.Inlines.Add(new Hyperlink());
            rtBlock.Blocks.Add(para);
            return rtBlock;
        }
    }
}