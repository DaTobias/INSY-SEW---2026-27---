namespace PC_Builder_Pattern.Builder;

public class PCBuilder
{
    private string _model = "KA";
    private string _brand = "HP";
    private string _cpu = "PC";
    private string _gpu = "PC";
    private string _motherboard = "PC";

    public PCBuilder WithModel(string model)
    {
        _model = model;
        return this;
    }
}