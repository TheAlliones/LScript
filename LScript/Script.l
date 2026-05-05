def int GenTarget()	return int (random * 100);

def int GetUserInput() return int read;

def int CompareValues(int t, int u)
{
	r = -1;
	if(u > t){ r = 1;}
	return r;
}


def void Main()
{
	target = GenTarget();
	user = GetUserInput();
	while(user != target)
	{
		print CompareValues(target,user);
		user = GetUserInput();
	}
	print true;

}