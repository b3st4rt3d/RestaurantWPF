using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RestoranWPF;

public partial class RestoranContext : DbContext
{
    public RestoranContext()
    {
    }

    public RestoranContext(DbContextOptions<RestoranContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Area> Areas { get; set; }

    public virtual DbSet<Composition> Compositions { get; set; }

    public virtual DbSet<Delivery> Deliveries { get; set; }

    public virtual DbSet<Dish> Dishes { get; set; }

    public virtual DbSet<DishType> DishTypes { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Ingredient> Ingredients { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderDish> OrderDishes { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<ViewComposition> ViewCompositions { get; set; }

    public virtual DbSet<ViewDish> ViewDishes { get; set; }

    public virtual DbSet<ViewEmployee> ViewEmployees { get; set; }

    public virtual DbSet<ViewOrder> ViewOrders { get; set; }

    public virtual DbSet<ViewOrderDish> ViewOrderDishes { get; set; }

    public virtual DbSet<ViewTotalInDay> ViewTotalInDays { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=Шулакова;Trusted_Connection=True;TrustServerCertificate=Yes");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Area>(entity =>
        {
            entity.ToTable("Area", tb => tb.HasTrigger("INS_Area"));

            entity.Property(e => e.AreaId)
                .ValueGeneratedNever()
                .HasColumnName("AreaID");
            entity.Property(e => e.Area1)
                .HasMaxLength(60)
                .IsFixedLength()
                .HasColumnName("Area");
        });

        modelBuilder.Entity<Composition>(entity =>
        {
            entity.ToTable("Composition", tb => tb.HasTrigger("INS_COMPOSITION"));

            entity.Property(e => e.CompositionId)
                .ValueGeneratedNever()
                .HasColumnName("CompositionID");
            entity.Property(e => e.DishId).HasColumnName("DishID");

            entity.HasOne(d => d.Dish).WithMany(p => p.Compositions)
                .HasForeignKey(d => d.DishId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Composition_Dish");

            entity.HasOne(d => d.IngredientNavigation).WithMany(p => p.Compositions)
                .HasForeignKey(d => d.Ingredient)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Composition_Ingredient");
        });

        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.ToTable("Delivery", tb => tb.HasTrigger("INS_Delivery"));

            entity.Property(e => e.DeliveryId)
                .ValueGeneratedNever()
                .HasColumnName("DeliveryID");
            entity.Property(e => e.AreaId).HasColumnName("AreaID");
            entity.Property(e => e.City)
                .HasMaxLength(60)
                .IsFixedLength();
            entity.Property(e => e.Home)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Number)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.Street)
                .HasMaxLength(60)
                .IsFixedLength();

            entity.HasOne(d => d.Area).WithMany(p => p.Deliveries)
                .HasForeignKey(d => d.AreaId)
                .HasConstraintName("FK_Delivery_Area");

            entity.HasOne(d => d.Order).WithMany(p => p.Deliveries)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_Delivery_Order");
        });

        modelBuilder.Entity<Dish>(entity =>
        {
            entity.ToTable("Dish", tb =>
                {
                    tb.HasTrigger("DEL_DISH");
                    tb.HasTrigger("INS_DISH");
                });

            entity.Property(e => e.DishId)
                .ValueGeneratedNever()
                .HasColumnName("DishID");
            entity.Property(e => e.DishTypeId).HasColumnName("DishTypeID");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.Price).HasColumnType("numeric(10, 2)");

            entity.HasOne(d => d.DishType).WithMany(p => p.Dishes)
                .HasForeignKey(d => d.DishTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Dish_DishType");
        });

        modelBuilder.Entity<DishType>(entity =>
        {
            entity.ToTable("DishType", tb => tb.HasTrigger("INS_DISHTYPE"));

            entity.Property(e => e.DishTypeId)
                .ValueGeneratedNever()
                .HasColumnName("DishTypeID");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsFixedLength();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Personal__2834371319A93F76");

            entity.ToTable("Employee", tb => tb.HasTrigger("INS_EMPLOYEE"));

            entity.Property(e => e.EmployeeId)
                .ValueGeneratedNever()
                .HasColumnName("EmployeeID");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.PositionId).HasColumnName("PositionID");
        });

        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.HasKey(e => e.IngredientId).HasName("PK_ingredient");

            entity.ToTable("Ingredient", tb => tb.HasTrigger("INS_INGREDIENT"));

            entity.Property(e => e.IngredientId)
                .ValueGeneratedNever()
                .HasColumnName("IngredientID");
            entity.Property(e => e.Name)
                .HasMaxLength(70)
                .IsFixedLength();
            entity.Property(e => e.Price).HasColumnType("numeric(15, 2)");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Order", tb =>
                {
                    tb.HasTrigger("DEL_ORDER");
                    tb.HasTrigger("INS_ORDER");
                });

            entity.Property(e => e.OrderId)
                .ValueGeneratedNever()
                .HasColumnName("OrderID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.StateId).HasColumnName("StateID");
            entity.Property(e => e.Total).HasColumnType("numeric(15, 2)");

            entity.HasOne(d => d.Employee).WithMany(p => p.Orders)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Order_Employee");

            entity.HasOne(d => d.State).WithMany(p => p.Orders)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK_Order_State");
        });

        modelBuilder.Entity<OrderDish>(entity =>
        {
            entity.HasKey(e => e.OrderDishId).HasName("PK_OrderDishID");

            entity.ToTable("OrderDish", tb => tb.HasTrigger("INS_ORDERDISH"));

            entity.Property(e => e.OrderDishId)
                .ValueGeneratedNever()
                .HasColumnName("OrderDishID");
            entity.Property(e => e.DishId).HasColumnName("DishID");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");

            entity.HasOne(d => d.Dish).WithMany(p => p.OrderDishes)
                .HasForeignKey(d => d.DishId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderDish_Dish");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderDishes)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderDish_Order");
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => e.PositionId).HasName("PK__Position__60BB9A59DD06C4BA");

            entity.ToTable("Position", tb => tb.HasTrigger("INS_POSITION"));

            entity.Property(e => e.PositionId)
                .ValueGeneratedNever()
                .HasColumnName("PositionID");
            entity.Property(e => e.Position1)
                .HasMaxLength(50)
                .HasColumnName("Position");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.ToTable("State");

            entity.Property(e => e.StateId)
                .ValueGeneratedNever()
                .HasColumnName("StateID");
            entity.Property(e => e.Background).HasMaxLength(50);
            entity.Property(e => e.State1)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("State");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACF5976154");

            entity.ToTable(tb => tb.HasTrigger("INS_USER"));

            entity.HasIndex(e => e.Login, "UQ__Users__5E55825B500ABE1B").IsUnique();

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("UserID");
            entity.Property(e => e.Access)
                .HasMaxLength(25)
                .IsFixedLength();
            entity.Property(e => e.Login).HasMaxLength(35);
            entity.Property(e => e.Password).HasMaxLength(10);
        });

        modelBuilder.Entity<ViewComposition>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewComposition");

            entity.Property(e => e.CompositionId).HasColumnName("CompositionID");
            entity.Property(e => e.DishId).HasColumnName("DishID");
            entity.Property(e => e.DishTypeId).HasColumnName("DishTypeID");
            entity.Property(e => e.Ingredient)
                .HasMaxLength(70)
                .IsFixedLength();
            entity.Property(e => e.IngredientId).HasColumnName("IngredientID");
            entity.Property(e => e.IngredientPrice).HasColumnType("numeric(15, 2)");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.Price).HasColumnType("numeric(10, 2)");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsFixedLength();
        });

        modelBuilder.Entity<ViewDish>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewDish");

            entity.Property(e => e.DishId).HasColumnName("DishID");
            entity.Property(e => e.DishTypeId).HasColumnName("DishTypeID");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.Price).HasColumnType("numeric(10, 2)");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsFixedLength();
        });

        modelBuilder.Entity<ViewEmployee>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewEmployee");

            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Position).HasMaxLength(50);
            entity.Property(e => e.PositionId).HasColumnName("PositionID");
        });

        modelBuilder.Entity<ViewOrder>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewOrder");

            entity.Property(e => e.Background).HasMaxLength(50);
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.State)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.StateId).HasColumnName("StateID");
            entity.Property(e => e.Total).HasColumnType("numeric(15, 2)");
        });

        modelBuilder.Entity<ViewOrderDish>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewOrderDish");

            entity.Property(e => e.DishId).HasColumnName("DishID");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.OrderDishId).HasColumnName("OrderDishID");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.Price).HasColumnType("numeric(10, 2)");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsFixedLength();
        });

        modelBuilder.Entity<ViewTotalInDay>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ViewTotalInDay");

            entity.Property(e => e.Total).HasColumnType("numeric(38, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
