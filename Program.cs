using System.Net.Security;
using Vector3DClass;
internal class Program
{
    static void Main(string[] args)
    {
        float elapsedTime = 0.0f;

        Vector3D velocity = new();
        Vector3D acceleration = new();

        Vector3D angularPosition = new();
        Vector3D angularVelocity = new();
        Vector3D angularAcceleration = new();
        Vector3D newAngularAcceleration = new();

        float mass1 = 1.20f;
        float mass2 = 4.90f;
        float radius = 0.35f;

        Vector3D r1 = new Vector3D((mass2 * radius) / (mass1 + mass2), 0, 0);
        Vector3D r2 = new Vector3D(radius - r1.GetX(), 0, 0);

        Vector3D leverArm = new();

        Vector3D centerOfMass = new Vector3D(0, 0, 0);
        //Vector3D invInertia = 1 / ((mass1 * r1 * r1) + (mass2 * r2 * r2));
        Vector3D forceVector = new();

        float Torque = 0.0f;

        Console.Write("Input desired length(in seconds) to run simulation: ");
        float simulationLength = float.Parse(Console.ReadLine());

        Console.WriteLine();

        Console.Write("Input the force magnitude to be applied: ");
        float inputForce = float.Parse(Console.ReadLine());
        forceVector.SetRectGivenPolar(inputForce, 30f);

        while (elapsedTime < simulationLength)
        {
            centerOfMass = velocity * elapsedTime + 0.5f * acceleration * elapsedTime * elapsedTime;
            velocity += acceleration * elapsedTime;

            angularPosition += angularVelocity * elapsedTime + 0.5f * angularAcceleration * elapsedTime * elapsedTime;

            //leverArm =  
            Torque = (leverArm.GetX() * forceVector.GetY()) - (leverArm.GetY() * forceVector.GetX());

            newAngularAcceleration = Torque * invInertia;
            angularVelocity += 0.5f * (newAngularAcceleration + angularAcceleration) * elapsedTime;
            angularAcceleration = newAngularAcceleration;


            elapsedTime += 0.02f;
            Console.WriteLine($"Angular Position: {angularPosition.PrintRect()}");
            Console.WriteLine($"Position of center of mass: {centerOfMass.PrintRect()}");
        }

    }
}

