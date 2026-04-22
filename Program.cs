using System;

class Program
{
    static void Main()
    {
        BankTransferConfig config = new BankTransferConfig();

        if (config.lang == "en")
            Console.WriteLine("Please insert the amount of money to transfer:");
        else
            Console.WriteLine("Masukkan jumlah uang yang akan di-transfer:");

        int amount = Convert.ToInt32(Console.ReadLine());

        int fee = amount <= config.transfer.threshold
            ? config.transfer.low_fee
            : config.transfer.high_fee;

        int total = amount + fee;

        if (config.lang == "en")
        {
            Console.WriteLine($"Transfer fee = {fee}");
            Console.WriteLine($"Total amount = {total}");
            Console.WriteLine("Select transfer method:");
        }
        else
        {
            Console.WriteLine($"Biaya transfer = {fee}");
            Console.WriteLine($"Total biaya = {total}");
            Console.WriteLine("Pilih metode transfer:");
        }

        for (int i = 0; i < config.methods.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {config.methods[i]}");
        }

        if (config.lang == "en")
            Console.WriteLine($"Please type \"{config.confirmation.en}\" to confirm the transaction:");
        else
            Console.WriteLine($"Ketik \"{config.confirmation.id}\" untuk mengkonfirmasi transaksi:");

        string confirm = Console.ReadLine();

        if ((config.lang == "en" && confirm == config.confirmation.en) ||
            (config.lang == "id" && confirm == config.confirmation.id))
        {
            Console.WriteLine(config.lang == "en"
                ? "The transfer is completed"
                : "Proses transfer berhasil");
        }
        else
        {
            Console.WriteLine(config.lang == "en"
                ? "Transfer is cancelled"
                : "Transfer dibatalkan");
        }
    }
}