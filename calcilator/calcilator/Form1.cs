namespace calcilator
{
    //Ognyan Ignatov, f123575
    public partial class Form1 : Form
    {
        //Needed variables 
        string curr = ""; //storing the current input in the textBox
        double num1 = 0;  //storing the double of curr
        string op = "";   //storing the operation which was selected
        bool opSelected = false; //flag we use to check if an operation is selected
        public Form1()
        {
            InitializeComponent();
        }

        //Digit buttons logic
        //First telling the program that the sender is a digit
        //If operation was selected previously, clean the textBox and type the new number
        //Adding the new digit to the currnet number and showing it in the textbox
        private void digits_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (opSelected)
            {
                curr = "";
                opSelected = !opSelected;
            }

            curr += b.Text;
            textBox1.Text = curr;
        }

        //Operation buttons logic (+,-,*,/)
        //Telling the program that the sender is an operation
        //Checking if there is actually a number we typed int, so we can save its double in num1
        //Save the operation and flag it as selected
        private void operators_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            if (curr != "")
            {
                num1 = double.Parse(curr);
            }
            op = b.Text;
            opSelected = !opSelected;
        }

        //Equals button logic
        //Checking first if everything is ok(we have a number and we have an operation)
        //Double parsing the second number and declaring a variable to save the result in
        //Using switch to catch the different operators cases
        //Printing out in textBox
        private void button15_Click(object sender, EventArgs e)
        {
            if (op == "" || curr == "")
            {
                return;
            }

            double num2 = double.Parse(curr);
            double result = 0;

            switch (op)
            {
                case "+":
                    result = num1 + num2;
                    break;

                case "-":
                    result = num1 - num2;
                    break;

                case "*":
                    result = num1 * num2;
                    break;

                case "/":
                    if (num2 != 0)
                    {
                        result = num1 / num2;
                        break;
                    }
                    else
                    {
                        return;
                    }
            }

            textBox1.Text = result.ToString();
            curr = result.ToString();
            op = "";
            opSelected = false;

        }

        //Clear button logic
        //Simply resetting everything to default
        private void button16_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            num1 = 0;
            op = "";
            curr = "";
            opSelected = false;
        }
        //Initialising UI components
        private void Form1_Load(object sender, EventArgs e)
        {
            foreach(Control c in this.Controls)
            {
                if(c is Button b)
                {
                    if(b.Tag == "digits")
                    {
                        b.Click += digits_Click;
                    }
                    else if(b.Tag == "operators")
                    {
                        b.Click += operators_Click;
                    }
                }
            }

            
        }
    }
}
