namespace ordination_test;

using Microsoft.EntityFrameworkCore;

using Service;
using Data;
using shared.Model;

[TestClass]
public class ServiceTest
{
    private DataService service;

    [TestInitialize]
    public void SetupBeforeEachTest()
    {
        var optionsBuilder = new DbContextOptionsBuilder<OrdinationContext>();
        optionsBuilder.UseInMemoryDatabase(databaseName: "test-database");
        var context = new OrdinationContext(optionsBuilder.Options);
        service = new DataService(context);
        service.SeedData();
    }

    [TestMethod]
    public void PatientsExist()
    {
        Assert.IsNotNull(service.GetPatienter());
    }

    [TestMethod]
    public void OpretDagligFast()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        DagligFast test = service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            2, 2, 1, 0, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(5, test.doegnDosis());

                Assert.AreEqual(2, service.GetDagligFaste().Count());
    }

    [TestMethod]
    public void OpretDagligSkæv()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        int antalFoer = service.GetDagligSkæve().Count();

        Dosis[] doser = new Dosis[]
        {
        new Dosis(new DateTime(2026, 12, 4, 8, 0, 0), 2),
        new Dosis(new DateTime(2026, 12, 4, 12, 0, 0), 2),
        new Dosis(new DateTime(2026, 12, 4, 18, 0, 0), 1)
        };

        DagligSkæv test = service.OpretDagligSkaev(
            patient.PatientId,
            lm.LaegemiddelId,
            doser,
            DateTime.Today,
            DateTime.Today.AddDays(3));

        Assert.AreEqual(5.0, test.doegnDosis());

        Assert.AreEqual(antalFoer + 1, service.GetDagligSkæve().Count());
    }

    [TestMethod]
    public void OpretPN()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        int antalFoer = service.GetPNs().Count();

        PN test = service.OpretPN(
            patient.PatientId,
            lm.LaegemiddelId,
            2,
            DateTime.Today,
            DateTime.Today.AddDays(3));

        Assert.AreEqual(0.0, test.doegnDosis());

        Assert.AreEqual(antalFoer + 1, service.GetPNs().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestAtKodenSmiderEnException()
    {
        // Herunder skal man så kalde noget kode,
        // der smider en exception.

        // Hvis koden _ikke_ smider en exception,
        // så fejler testen.

        Console.WriteLine("Her kommer der ikke en exception. Testen fejler.");
    }
}