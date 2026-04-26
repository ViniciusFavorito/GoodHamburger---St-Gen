using GoodHamburger.API.Data;
using GoodHamburger.API.DTOs;
using GoodHamburger.API.Services;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburger.Tests;

[TestClass]
public class OrderServiceTests
{
    private AppDbContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureCreated(); // aplica seed do cardápio
        return db;
    }

    // ---------------------------------------------------------------
    // Descontos
    // ---------------------------------------------------------------

    [TestMethod]
    public void Sanduiche_Batata_Refri_Deve_Ter_20_Porcento_Desconto()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        // X Burger(1) + Batata(4) + Refri(5)
        var (pedido, erro) = service.CreateOrder(new CreateOrderRequest { ItemIds = [1, 4, 5] });

        Assert.IsNull(erro);
        Assert.IsNotNull(pedido);
        Assert.AreEqual(20m, pedido.DiscountPercent);
        Assert.AreEqual(9.50m, pedido.Subtotal);
        Assert.AreEqual(1.90m, pedido.DiscountAmount);
        Assert.AreEqual(7.60m, pedido.Total);
    }

    [TestMethod]
    public void Sanduiche_Refri_Deve_Ter_15_Porcento_Desconto()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        // X Egg(2) + Refri(5)
        var (pedido, erro) = service.CreateOrder(new CreateOrderRequest { ItemIds = [2, 5] });

        Assert.IsNull(erro);
        Assert.IsNotNull(pedido);
        Assert.AreEqual(15m, pedido.DiscountPercent);
        Assert.AreEqual(7.00m, pedido.Subtotal);
        Assert.AreEqual(1.05m, pedido.DiscountAmount);
        Assert.AreEqual(5.95m, pedido.Total);
    }

    [TestMethod]
    public void Sanduiche_Batata_Deve_Ter_10_Porcento_Desconto()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        // X Bacon(3) + Batata(4)
        var (pedido, erro) = service.CreateOrder(new CreateOrderRequest { ItemIds = [3, 4] });

        Assert.IsNull(erro);
        Assert.IsNotNull(pedido);
        Assert.AreEqual(10m, pedido.DiscountPercent);
        Assert.AreEqual(9.00m, pedido.Subtotal);
        Assert.AreEqual(0.90m, pedido.DiscountAmount);
        Assert.AreEqual(8.10m, pedido.Total);
    }

    [TestMethod]
    public void Apenas_Sanduiche_Nao_Deve_Ter_Desconto()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        var (pedido, erro) = service.CreateOrder(new CreateOrderRequest { ItemIds = [1] });

        Assert.IsNull(erro);
        Assert.IsNotNull(pedido);
        Assert.AreEqual(0m, pedido.DiscountPercent);
        Assert.AreEqual(5.00m, pedido.Subtotal);
        Assert.AreEqual(0m, pedido.DiscountAmount);
        Assert.AreEqual(5.00m, pedido.Total);
    }

    [TestMethod]
    public void Apenas_Acompanhamentos_Nao_Deve_Ter_Desconto()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        // Batata(4) + Refri(5) sem sanduíche
        var (pedido, erro) = service.CreateOrder(new CreateOrderRequest { ItemIds = [4, 5] });

        Assert.IsNull(erro);
        Assert.IsNotNull(pedido);
        Assert.AreEqual(0m, pedido.DiscountPercent);
    }

    // ---------------------------------------------------------------
    // Validações
    // ---------------------------------------------------------------

    [TestMethod]
    public void Dois_Sanduiches_Deve_Retornar_Erro()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        // X Burger(1) + X Bacon(3)
        var (pedido, erro) = service.CreateOrder(new CreateOrderRequest { ItemIds = [1, 3] });

        Assert.IsNull(pedido);
        Assert.IsNotNull(erro);
        StringAssert.Contains(erro, "sanduíche");
    }

    [TestMethod]
    public void Duas_Batatas_Deve_Retornar_Erro()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        // Batata(4) duas vezes
        var (pedido, erro) = service.CreateOrder(new CreateOrderRequest { ItemIds = [4, 4] });

        Assert.IsNull(pedido);
        Assert.IsNotNull(erro);
        StringAssert.Contains(erro, "batata");
    }

    [TestMethod]
    public void Dois_Refrigerantes_Deve_Retornar_Erro()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        var (pedido, erro) = service.CreateOrder(new CreateOrderRequest { ItemIds = [5, 5] });

        Assert.IsNull(pedido);
        Assert.IsNotNull(erro);
        StringAssert.Contains(erro, "refrigerante");
    }

    [TestMethod]
    public void Item_Inexistente_Deve_Retornar_Erro()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        var (pedido, erro) = service.CreateOrder(new CreateOrderRequest { ItemIds = [99] });

        Assert.IsNull(pedido);
        Assert.IsNotNull(erro);
        StringAssert.Contains(erro, "99");
    }

    [TestMethod]
    public void Pedido_Sem_Itens_Deve_Retornar_Erro()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        var (pedido, erro) = service.CreateOrder(new CreateOrderRequest { ItemIds = [] });

        Assert.IsNull(pedido);
        Assert.IsNotNull(erro);
    }

    // ---------------------------------------------------------------
    // CRUD básico
    // ---------------------------------------------------------------

    [TestMethod]
    public void Pedido_Criado_Deve_Ser_Encontrado_Por_Id()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        var (criado, _) = service.CreateOrder(new CreateOrderRequest { ItemIds = [1] });
        var encontrado = service.GetOrderById(criado!.Id);

        Assert.IsNotNull(encontrado);
        Assert.AreEqual(criado.Id, encontrado.Id);
    }

    [TestMethod]
    public void Pedido_Deletado_Nao_Deve_Ser_Encontrado()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        var (criado, _) = service.CreateOrder(new CreateOrderRequest { ItemIds = [1] });
        service.DeleteOrder(criado!.Id);

        Assert.IsNull(service.GetOrderById(criado.Id));
    }

    [TestMethod]
    public void Atualizar_Pedido_Deve_Recalcular_Desconto()
    {
        using var db = CriarContexto();
        var service = new OrderService(db);

        // Cria sem desconto
        var (criado, _) = service.CreateOrder(new CreateOrderRequest { ItemIds = [1] });
        Assert.AreEqual(0m, criado!.DiscountPercent);

        // Atualiza adicionando batata e refri → 20%
        var (atualizado, erro) = service.UpdateOrder(criado.Id, new UpdateOrderRequest { ItemIds = [1, 4, 5] });

        Assert.IsNull(erro);
        Assert.AreEqual(20m, atualizado!.DiscountPercent);
    }
}
