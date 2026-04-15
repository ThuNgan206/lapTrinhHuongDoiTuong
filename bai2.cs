using System;

class PhanSo
{
    private int _tuSo;
    private int _mauSo;

    public void Nhap()
    {
        Console.Write("Nhap tu so: ");
        _tuSo = int.Parse(Console.ReadLine());

        Console.Write("Nhap mau so: ");
        _mauSo = int.Parse(Console.ReadLine());
    }

    public void Xuat()
    {
        Console.Write(_tuSo + "/" + _mauSo + " ");
    }

    public double GiaTri()
    {
        return (double)_tuSo / _mauSo;
    }
}

class DSPhanSo
{
    private PhanSo[] ds;
    private int n;

    public void Nhap()
    {
        Console.Write("Nhap so phan so: ");
        n = int.Parse(Console.ReadLine());

        ds = new PhanSo[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Nhap phan so thu " + (i + 1));
            ds[i] = new PhanSo();
            ds[i].Nhap();
        }
    }

    public void Xuat()
    {
        for (int i = 0; i < n; i++)
            ds[i].Xuat();
        Console.WriteLine();
    }

    public PhanSo Max()
    {
        PhanSo max = ds[0];

        for (int i = 1; i < n; i++)
        {
            if (ds[i].GiaTri() > max.GiaTri())
                max = ds[i];
        }

        return max;
    }

    public void SapXep()
    {
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (ds[i].GiaTri() > ds[j].GiaTri())
                {
                    PhanSo t = ds[i];
                    ds[i] = ds[j];
                    ds[j] = t;
                }
            }
        }
    }
}

class Program
{
    static void Main()
    {
        DSPhanSo ds = new DSPhanSo();

        ds.Nhap();

        Console.WriteLine("Danh sach phan so:");
        ds.Xuat();

        Console.Write("Phan so lon nhat: ");
        ds.Max().Xuat();
        Console.WriteLine();

        ds.SapXep();

        Console.WriteLine("Sau khi sap xep:");
        ds.Xuat();
    }
}