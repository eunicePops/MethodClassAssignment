namespace MethodClassAssignment { 
    class Program { 
        static void Main(string[] args) {
            //instantiate the class
            MathsMethod maths = new MathsMethod();
            //call the method in the class passing in two numbers 
            maths.Add(2, 4);
            //call the method in the class specifying the parameters by name
            maths.Add(b: 3, a: 5);
        }
    }
}