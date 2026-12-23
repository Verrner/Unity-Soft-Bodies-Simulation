namespace SBS.Collisions
{
    public interface ICollider
    {
        protected IConvexColliderPart[] ConvexParts { get; }

        public CollisionContext IsColliding(ICollider collider)
        {
            foreach (var part in ConvexParts)
            {
                foreach (var colliderPart in collider.ConvexParts)
                {
                    var context = part.IsColliding(colliderPart);
                    if (context.Collided)
                        return context;
                }
            }

            return CollisionContext.CreateNotCollidedContext();
        }
    }
}