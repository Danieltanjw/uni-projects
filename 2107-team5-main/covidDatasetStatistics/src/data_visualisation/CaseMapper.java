/*
 * Done by:Brandon Neo
 */
package data_visualisation;

import java.io.IOException;
import java.io.FileReader;
import java.io.BufferedReader;
import java.util.Hashtable;
import org.apache.hadoop.io.IntWritable;
import org.apache.hadoop.io.LongWritable;
import org.apache.hadoop.io.Text;
import org.apache.hadoop.mapreduce.Mapper;

public class CaseMapper extends Mapper<LongWritable, Text, Text, IntWritable>  {
	  Hashtable<String, String> countryCodes = new Hashtable<>();
	  @Override
	  protected void setup(Mapper<LongWritable, Text, Text, IntWritable>.Context context) throws IOException, InterruptedException {
	    BufferedReader br = new BufferedReader(new FileReader("continent_full.tsv"));
	    String line = null;
	  
	    while(true) {
	      line = br.readLine();
	      if (line != null) {
	        String parts[] = line.split("\t");
	        countryCodes.put(parts[0],parts[1]);
	       // System.out.println(parts[0]+"what is inside "+parts[1]);
	      } else {
	        break;
	      }
	    }
	    br.close();
	  }

	  @Override
	  protected void map(LongWritable key, Text value, Mapper<LongWritable, Text, Text, IntWritable>.Context context) throws IOException, InterruptedException {
	    String[] parts = value.toString().split(","); 
	  float total =0;
	  int count=0;
	   int totalNewAvgcase = 0;
	    String countryCode = parts[0];   
	    String avgCase = parts[3];
	    String countryName = countryCodes.get(countryCode);
	        //	 System.out.println(countryCode+" "+avgCase);
	    	 context.write(new Text(countryCode +" "+avgCase), new IntWritable(1));
	    	// System.out.println("mapper " + new Text(countryCode).toString() + new Text(avgCase).toString());

	  }
	
	}

