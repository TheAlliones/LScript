def Deep(int x)
{
	if(x > 0)
	{
		Deep(x - 1);
	}
}

def Main()
{
	Deep(10000);
	print 1;
}