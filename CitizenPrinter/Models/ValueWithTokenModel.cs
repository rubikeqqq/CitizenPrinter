using CommunityToolkit.Mvvm.Messaging.Messages;

namespace CitizenPrinter.Models
{
    public class StringValueWithTokenModel : ValueChangedMessage<string>
    {
        public StringValueWithTokenModel(string value) : base(value)
        {

        }

        public string? Token { get; set; } = string.Empty;
    }

    public class BoolValueWithTokenModel : ValueChangedMessage<bool>
    {
        public BoolValueWithTokenModel(bool value) : base(value)
        {
        }
        public string? Token { get; set; } = string.Empty;
    }
}
