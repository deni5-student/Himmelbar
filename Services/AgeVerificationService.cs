namespace Himmelbar.Services
{
    public class AgeVerificationService
    {
        public bool CanOrderProduct(bool? isOver18, bool containsAlcohol)
        {
            if (isOver18 == null)
            {
                return false;
            }

            if (containsAlcohol)
            {
                return isOver18 == true;
            }

            return true;
        }
    }
}