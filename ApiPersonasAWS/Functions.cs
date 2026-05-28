using System.Net;
using Amazon.Lambda.Core;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Annotations;
using Amazon.Lambda.Annotations.APIGateway;
using ApiPersonasAWS.Models;
using Newtonsoft.Json;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace ApiPersonasAWS;

public class Functions
{
    private List<Persona> personas;

    /// <summary>
    /// Default constructor that Lambda will invoke.
    /// </summary>
    public Functions()
    {
        this.personas = new List<Persona>
        {
            new Persona { IdPersona = 1, Nombre = "Juan", Email = "juan@example.com", Edad = 30 },
            new Persona { IdPersona = 2, Nombre = "Beatriz", Email = "beatriz@example.com", Edad = 25 },
            new Persona { IdPersona = 3, Nombre = "Pedro", Email = "pedro@example.com", Edad = 40 },
            new Persona { IdPersona = 4, Nombre = "Patricia", Email = "patricia@example.com", Edad = 35 }
        };
    }


    /// <summary>
    /// A Lambda function to respond to HTTP Get methods from API Gateway
    /// </summary>
    /// <remarks>
    /// This uses the <see href="https://github.com/aws/aws-lambda-dotnet/blob/master/Libraries/src/Amazon.Lambda.Annotations/README.md">Lambda Annotations</see> 
    /// programming model to bridge the gap between the Lambda programming model and a more idiomatic .NET model.
    /// 
    /// This automatically handles reading parameters from an APIGatewayProxyRequest
    /// as well as syncing the function definitions to serverless.template each time you build.
    /// 
    /// If you do not wish to use this model and need to manipulate the API Gateway 
    /// objects directly, see the accompanying Readme.md for instructions.
    /// </remarks>
    /// <param name="context">Information about the invocation, function, and execution environment</param>
    /// <returns>The response as an implicit <see cref="APIGatewayProxyResponse"/></returns>
    [LambdaFunction]
    [RestApi(LambdaHttpMethod.Get, "/")]
    public IHttpResult Get(ILambdaContext context)
    {
        context.Logger.LogInformation("Handling the 'Get' Request");
        string json = JsonConvert.SerializeObject(this.personas);

        return HttpResults.Ok(json);
    }

    [LambdaFunction]
    [RestApi(LambdaHttpMethod.Get, "/find/{id}")]
    public IHttpResult Find(int id, ILambdaContext context)
    {
        context.Logger.LogInformation("Handling the 'Find' Request");
        Persona persona = this.personas.FirstOrDefault(p => p.IdPersona == id);
        string json = JsonConvert.SerializeObject(persona);
        return HttpResults.Ok(json);
    }

    [LambdaFunction]
    [RestApi(LambdaHttpMethod.Post, "/post")]
    public IHttpResult Post([FromBody] Persona persona, ILambdaContext context)
    {
        context.Logger.LogInformation("Handling the 'Create' Request");
        this.personas.Add(persona);
        string json = JsonConvert.SerializeObject(persona);
        return HttpResults.Ok(json);
    }
}
