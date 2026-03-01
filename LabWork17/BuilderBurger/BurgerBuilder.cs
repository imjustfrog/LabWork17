using LabWork17.FolderModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabWork17.BuilderBurger
{
    public class BurgerBuilder : IBuilderBurger
    {
        private Burgers _burger;

        public BurgerBuilder()
        {
            _burger = new Burgers();
        }
        public Burgers GetBurgers()
        {
            Burgers burger = _burger;
            _burger = new Burgers();
            return burger;
        }

        IBuilderBurger IBuilderBurger.AddBacon()
        {
            _burger.Bacon = true;
            return this;
        }

        IBuilderBurger IBuilderBurger.AddCheese()
        {
            _burger.Cheese = true;
            return this;
        }

        IBuilderBurger IBuilderBurger.AddLetuce()
        {
            _burger.Letuce = true;
            return this;
        }

        IBuilderBurger IBuilderBurger.AddPickles()
        {
            _burger.Pickles = true;
            return this;
        }

        IBuilderBurger IBuilderBurger.AddTomato()
        {
            _burger.Tomato = true;
            return this;
        }

        Burgers IBuilderBurger.GetBurgers()
        {
            throw new NotImplementedException();
        }
    }
}
