using System.Reflection.Metadata.Ecma335;

namespace YarovyiRostyslav07._12
{
    // Завдання 1

    //public interface ICalc
    //{
    //    int Less(int valueToCompare);
    //    int Greater(int valueToCompare);
    //}

    //public class Array : ICalc
    //{
    //    private int[] _elements;
    //    public Array(int[] elements)
    //    {
    //        _elements = elements;
    //    }

    //    public int Less(int valueToCompare)
    //    {
    //        int count = 0;
    //        foreach (var element in _elements)
    //        {
    //            if (element < valueToCompare)
    //            {
    //                count++;
    //            }
    //        }
    //        return count;
    //    }

    //    public int Greater(int valueToCompare)
    //    {
    //        int count = 0;
    //        foreach (var element in _elements)
    //        {
    //            if (element > valueToCompare)
    //            {
    //                count++;
    //            }
    //        }
    //        return count;
    //    }
    //}
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        ICalc myArray = new Array(new int[] { 1, 5, 8, 12, 20, 3, 7 });
    //        int lessCount = myArray.Less(10);
    //        int greaterCount = myArray.Greater(10);
    //        Console.WriteLine($"How many elements are less than 10: {lessCount}");
    //        Console.WriteLine($"How many elements are greater than 10: {greaterCount}");
    //    }
    //}


    //---------------------------------------------------------------------------------------------


    // Завдання 2

    //public interface IOutput2
    //{
    //    void ShowEven();
    //    void ShowOdd();
    //}

    //public class Array : IOutput2
    //{
    //    private int[] _elements;
    //    public Array(int[] elements)
    //    {
    //        _elements = elements;
    //    }

    //    public void ShowEven()
    //    {
    //        Console.Write("Even elements: ");
    //        foreach (var element in _elements)
    //        {
    //            if (element % 2 == 0)
    //            {
    //                Console.WriteLine(element + " ");
    //            }
    //        }
    //        Console.WriteLine();
    //    }

    //    public void ShowOdd()
    //    {
    //        Console.WriteLine("Odd elements: ");
    //        foreach (var element in _elements)
    //        {
    //            if (element % 2 != 0)
    //            {
    //                Console.WriteLine(element + " ");
    //            }
    //        }
    //        Console.WriteLine();
    //    }
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        IOutput2 myArray = new Array(new int[] { 1, 5, 8, 12, 20, 3, 7 });
    //        myArray.ShowEven();
    //        myArray.ShowOdd();
    //    }
    //}


    //---------------------------------------------------------------------------------------------


    // Завдання 3

    //public interface ICalc2
    //{
    //    int CountDistinct();
    //    int EqualToValue(int valueToCompare);
    //}

    //public class Array : ICalc2
    //{
    //    private int[] _elements;
    //    public Array(int[] elements)
    //    {
    //        _elements = elements;
    //    }
    //    public int CountDistinct()
    //    {
    //        int[] temp = new int[_elements.Length];
    //        int distinctCount = 0;
    //        foreach (var element in _elements)
    //        {
    //            bool isDisinct = true;
    //            for (int i = 0; i < distinctCount; i++)
    //            {
    //                if (temp[i] == element)
    //                {
    //                    isDisinct = false;
    //                    break;
    //                }
    //            }
    //            if (isDisinct)
    //            {
    //                temp[distinctCount] = element;
    //                distinctCount++;
    //            }
    //        }
    //        return distinctCount;
    //    }
    //    public int EqualToValue(int valueToCompare)
    //    {
    //        int count = 0;
    //        foreach (var element in _elements)
    //        {
    //            if (element == valueToCompare)
    //            {
    //                count++;
    //            }
    //        }
    //        return count;
    //    }
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        ICalc2 myArray = new Array(new int[] { 1, 5, 8, 12, 20, 3, 7, 5, 8, 1 });
    //        int distinctCount = myArray.CountDistinct();
    //        int equalCount = myArray.EqualToValue(50);
    //        Console.WriteLine($"Number of distinct elements: {distinctCount}");
    //        Console.WriteLine($"Number of elements equal to 50: {equalCount}");
    //    }
    //}


    //---------------------------------------------------------------------------------------------


    // Завдання 4

    //public interface IRemoteControl
    //{
    //    void TurnOn();
    //    void TurnOff();
    //    void SetChannel(int channel);
    //}

    //public class Television : IRemoteControl 
    //{ 
    //    private bool _isOn = false;
    //    private int _currentChannel = 1;
    //    public void TurnOn()
    //    {
    //        _isOn = true;
    //        Console.WriteLine("Television is turned on.");
    //    }
    //    public void TurnOff()
    //    {
    //        _isOn = false;
    //        Console.WriteLine("Television is turned off.");
    //    }
    //    public void SetChannel(int channel)
    //    {
    //        if (_isOn)
    //        {
    //            _currentChannel = channel;
    //            Console.WriteLine($"Television channel set to {channel}.");
    //        }
    //        else
    //        {
    //            Console.WriteLine("Device is off. Please turn it on first.");
    //        }
    //    }
    //}
    //public class Radio : IRemoteControl
    //{
    //    private bool _isOn = false;
    //    private int _currentChannel = 1;
    //    public void TurnOn()
    //    {
    //        _isOn = true;
    //        Console.WriteLine("Radio is turned on.");
    //    }
    //    public void TurnOff()
    //    {
    //        _isOn = false;
    //        Console.WriteLine("Radio is turned off.");
    //    }
    //    public void SetChannel(int channel)
    //    {
    //        if (_isOn)
    //        {
    //            _currentChannel = channel;
    //            Console.WriteLine($"Radio channel set to {channel}.");
    //        }
    //        else
    //        {
    //            Console.WriteLine("Device is off. Please turn it on first.");
    //        }
    //    }
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        IRemoteControl remoteControl = new Radio();
    //        remoteControl.TurnOn();
    //        remoteControl.SetChannel(5);
    //        remoteControl.TurnOff();
    //        remoteControl = new Television();
    //        remoteControl.TurnOn();
    //        remoteControl.TurnOff();
    //        remoteControl.SetChannel(10);
    //    }
    //}


    //---------------------------------------------------------------------------------------------


    // Завдання 5. Створіть інтерфейс IValidator. Це інтерфейс для перевірки коректності даних. Методи інтерфейсу:
    //Validate().
    //Реалізуйте його для класів, які перевіряють дані користувача(наприклад, валідація пароля і валідація поштової адреси).

    public interface Ivalidator
    {
        bool Validator();
    }

    public class PasswordValidator : Ivalidator
    {
        private string _password;
        public PasswordValidator(string password)
        {
            _password = password;
        }
        public bool Validator()
        {
            if (_password.Length < 8)
            {
                return false;
            }
            bool hasUpper = false;
            bool hasDigit = false;
            bool hasSpecial = false;
            foreach (var ch in _password)
            {
                int code = (int)ch;
                if (code >= 65 && code <= 90)
                { 
                    hasUpper = true;
                }
                else if (code >= 48 && code <= 57)
                {
                    hasDigit = true;
                }
                else if ((code >= 33 && code <= 47) || (code >= 58 && code <= 64) ||
                        (code >= 91 && code <= 96) || (code >= 123 && code <= 126))
                {
                    hasSpecial = true;
                }
            }
            return hasUpper && hasDigit && hasSpecial;
        }
    }

    public class EmailAddressValidator : Ivalidator
    {
        private string _email;
        public EmailAddressValidator(string email)
        {
            _email = email;
        }
        public bool Validator()
        {
            if (_email.Length < 8)
            {
                return false;
            }
            bool allSpaces = true;
            foreach (var ch in _email)
            {
                if (ch != ' ')
                {
                    allSpaces = false;
                    break;
                }
            }
            if (allSpaces)
            {
                return false;
            }
            int atCount = 0;
            int atIndex = -1;
            int lastDotIndex = -1;
            for (int i = 0; i < _email.Length; i++)
            {
                char ch = _email[i];
                if (ch == '@')
                {
                    atCount++;
                    atIndex = i;
                }
                else if (ch == '.')
                {
                    lastDotIndex = i;
                }
                else if (ch == ' ')
                {
                    return false;
                }
            }
            if (atCount != 1 || atIndex == 0 || lastDotIndex < atIndex + 2 || lastDotIndex == _email.Length - 1)
            {
                return false;
            }
            return true;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Ivalidator password = new PasswordValidator("P@ssw0rd");
            Console.WriteLine($"Is the password valid? {password.Validator()}");
            Ivalidator email = new EmailAddressValidator("Email@gmail.com");
            Console.WriteLine($"Is the email valid? {email.Validator()}");
        }
    }
}
