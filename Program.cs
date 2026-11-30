using Vector3DClass;

internal class Program
{
    static void Main(string[] args)
    {
        const float dt = 0.02f;

        float mass1 = 1.20f, mass2 = 4.90f, radius = 0.35f;
        float totalMass = mass1 + mass2;

        // distances from center of mass
        float r1 = (mass2 * radius) / totalMass;   // small mass, on -x side
        float r2 = radius - r1;                    // large mass, on +x side
        float inertia = mass1 * r1 * r1 + mass2 * r2 * r2;

        // linear state (center of mass starts at origin)
        Vector3D centerOfMass = new Vector3D(0, 0, 0);
        Vector3D velocity = new Vector3D(0, 0, 0);

        // rotational state (scalars, about z)
        float theta = 0f, omega = 0f, alpha = 0f;

        Console.Write("Input desired length (in seconds) to run simulation: ");
        float simulationLength = float.Parse(Console.ReadLine());
        Console.Write("Input the force magnitude to be applied: ");
        float inputForce = float.Parse(Console.ReadLine());

        Vector3D force = new Vector3D();
        force.SetRectGivenPolar(inputForce, 30f);  // check degrees vs radians

        // constant for the whole run
        Vector3D acceleration = force * (1f / totalMass);

        // initial angular acceleration at t = 0 (theta = 0)
        float lx = -r1 * MathF.Cos(theta);
        float ly = -r1 * MathF.Sin(theta);
        float torque = lx * force.GetY() - ly * force.GetX();
        alpha = torque / inertia;

        float elapsedTime = 0f;
        int steps = (int)MathF.Round(simulationLength / dt);

        for (int i = 0; i < steps; i++)
        {
            // positions (Verlet step 1)
            centerOfMass += velocity * dt + acceleration * (0.5f * dt * dt);
            theta += omega * dt + 0.5f * alpha * dt * dt;

            // new accelerations at new positions
            lx = -r1 * MathF.Cos(theta);
            ly = -r1 * MathF.Sin(theta);
            torque = lx * force.GetY() - ly * force.GetX();
            float newAlpha = torque / inertia;
            Vector3D newAcceleration = force * (1f / totalMass); // constant force

            // velocities (Verlet step 2)
            omega += 0.5f * (alpha + newAlpha) * dt;
            velocity += (acceleration + newAcceleration) * (0.5f * dt);

            // old = new
            alpha = newAlpha;
            acceleration = newAcceleration;

            elapsedTime += dt;
            Console.WriteLine($"t = {elapsedTime:F2}  Angular Position: {theta:F4} rad  " +
                              $"Center of mass: {centerOfMass.PrintRect()}");
        }
    }
}

