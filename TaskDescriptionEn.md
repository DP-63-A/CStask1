# Vector and Matrix Education Project

## License Agreement
Before you begin, please read the [License Agreement](license.txt)

## Author Information
Author information can be found [here](Authors.txt)

## Task Statement

Using the VectorAndMatrixEducationProject project template, implement the necessary functionality for working with vectors and matrices of arbitrary size in the Vector and Matrix classes.

**For vectors, implement:**  
1. A default constructor that creates a vector in three-dimensional space;  
2. A constructor with an integer parameter that creates a vector of the appropriate size;  
3. A constructor with a parameter that creates a vector based on an existing array;  
4. Methods for adding, subtracting, and creating the dot product of vectors;  
5. Operators for adding, subtracting, and performing the dot product of vectors;  
6. Operators for multiplying a vector by a number and a number by a vector;  
7. A method for converting a vector to a string;  
9. A public property that returns the vector's dimension;  
10. An indexer that allows you to read or set the value of vector elements;  
11. A property that returns a reference to an array.  

**For matrices, implement:**
1. A default constructor that creates a 3x3 matrix;  
2. A constructor with integer parameters that create a matrix with the corresponding number of rows and columns;  
3. A constructor with a parameter that creates a matrix based on an existing two-dimensional array;  
4. Methods for adding, subtracting, and multiplying matrices;  
5. Operators for adding, subtracting, and multiplying matrices;  
6. Operators for multiplying a vector by a matrix and a matrix by a vector;  
7. Operators for multiplying a number by a matrix and a matrix by a number;  
8. A method for converting a matrix to a row;  
9. Public properties returning the number of rows and columns of a matrix;  
10. An indexer for reading or setting the value of matrix elements;  
11. A property that returns a reference to a two-dimensional array.  

**When implementing the program, it is important to note that, from a mathematical perspective, adding (subtracting, or performing a dot product) two vectors of different sizes is invalid. Therefore, when attempting to perform these operations on vectors of different sizes, the method should throw an InvalidOperationException() exception. Matrix operations should be implemented in a similar manner.**

The correctness of the method implementation should be verified using unit tests.