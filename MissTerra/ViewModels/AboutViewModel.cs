namespace MissTerra.ViewModels
{
    public class AboutViewModel
    {
        public int CartItemCount { get; set; }
        public bool IsAuthenticated { get; set; }
        public string UserName { get; set; } = string.Empty;

        // Company Information
        public string CompanyName { get; set; } = "MISSTERA";
        public string FoundedYear { get; set; } = "2020";
        public string Story { get; set; } = "MISSTERA was born from a passion for elegant, modern fashion that empowers women to express their unique style. What started as a small boutique has grown into a beloved brand for women who appreciate quality, craftsmanship, and timeless design.";

        public List<TeamMember> TeamMembers { get; set; } = new List<TeamMember>
        {
            new TeamMember { Name = "Maria Khan", Position = "Founder & Creative Director", ImageUrl = "/images/team/team1.jpg" },
            new TeamMember { Name = "Sara Ahmed", Position = "Head of Design", ImageUrl = "/images/team/team2.jpg" },
            new TeamMember { Name = "Zara Malik", Position = "Marketing Manager", ImageUrl = "/images/team/team3.jpg" },
            new TeamMember { Name = "Ayesha Ali", Position = "Customer Experience", ImageUrl = "/images/team/team4.jpg" }
        };

        public List<BrandValue> BrandValues { get; set; } = new List<BrandValue>
        {
            new BrandValue { Icon = "gem", Title = "Quality Craftsmanship", Description = "Every piece is crafted with attention to detail and premium materials." },
            new BrandValue { Icon = "heart", Title = "Women Empowerment", Description = "Designs that make women feel confident, beautiful, and empowered." },
            new BrandValue { Icon = "globe2", Title = "Sustainable Practices", Description = "Committed to ethical production and sustainable fashion." },
            new BrandValue { Icon = "star", Title = "Timeless Elegance", Description = "Classic designs that transcend seasonal trends." }
        };
    }

    public class TeamMember
    {
        public string Name { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }

    public class BrandValue
    {
        public string Icon { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}