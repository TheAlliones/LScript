def PrintTwoTimes(int a)
{
	print a;
	print a;
}

def Increase(int i)
{
	if(i < 32)
	{
		i = i+1;
		print(i);
	}
}



def Main()
{
	a = 5;

	b = 9;

	c = (a+b)*(11%3);
	Increase(c);
}