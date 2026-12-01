using Vector3DClass;
/**
 * @author Keegan Graves
 * Class program contains processes for simulating rotational dynamics using a
 * lopsided dumbbell with two different weight. The simulations tracks how the
 * dumbbell translates linearly and how it rotates after a force is applied.
 * 
 * -----------------------------
 * DECLARED VARIABLE UNIT CHART:
 * dt, elapsedTime, simulationLength - Seconds
 * mass1, mass2, totalMass - Kilograms
 * radius, r1, r2, centerOfMass, lx, ly - Meters
 * inertia - Kilogram meters squared
 * velocity - Meters per second
 * acceleration, newAcceleration - Meters per second squared
 * inputForce, force - Newtons
 * torque - Newton meters
 * theta - Radians
 * omega - Radians per second
 * alpha, newAlpha - Radians per second squared
 * -----------------------------
 * 
 * v1.0 - 11/30/2026
 * */
internal class Program
{
    static void Main(string[] args)
    {
        const float dt = 0.02f; //Set time step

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
        force.SetRectGivenPolar(inputForce, 30f); //Force direction is a fixed 30 degrees

        // constant for the whole run
        Vector3D acceleration = force * (1f / totalMass);

        // initial angular acceleration at t = 0 (theta = 0)
        float lx = -r1 * MathF.Cos(theta);
        float ly = -r1 * MathF.Sin(theta);
        float torque = lx * force.GetY() - ly * force.GetX();
        alpha = torque / inertia;

        float elapsedTime = 0f;

        //Calculate steps for the for loops
        int steps = (int)MathF.Round(simulationLength / dt);

        //For loops are more reliable and less error prone than while loops
        for (int i = 0; i < steps; i++) 
        {
            // increment centerOfMass position according to velocity verlet
            centerOfMass += velocity * dt + acceleration * (0.5f * dt * dt); 

            // Increment rotation angle according to velocity verlet
            theta += omega * dt + 0.5f * alpha * dt * dt;

            // new accelerations at new positions
            lx = -r1 * MathF.Cos(theta);
            ly = -r1 * MathF.Sin(theta);
            torque = lx * force.GetY() - ly * force.GetX();
            float newAlpha = torque / inertia;
            Vector3D newAcceleration = force * (1f / totalMass); // constant force

            //Adjust angular velocity 
            omega += 0.5f * (alpha + newAlpha) * dt;

            //Adjust linear velocity
            velocity += (acceleration + newAcceleration) * (0.5f * dt);

            // old = new
            alpha = newAlpha;
            acceleration = newAcceleration;

            //Increment elapsed time
            elapsedTime += dt;
            Console.WriteLine($"t = {elapsedTime:F2}  Angular Position: {theta:F4} rad  " +
                              $"Center of mass: {centerOfMass.PrintRect()}");
        }
    }
}

